using ThreadVsTaskPlayground.Examples;

Console.WriteLine("Prompt 16 - Minimal deterministic test runner");
Console.WriteLine("No test framework existed in the empty workspace. xUnit or MSTest would be a good next step when NuGet restore is available.");
Console.WriteLine();

var tests = new (string Name, Func<Task> Run)[]
{
    ("Task-based report generation completes successfully", TestTaskBasedReportGenerationAsync),
    ("Async dashboard loading returns expected data", TestDashboardLoadingAsync),
    ("Task.WhenAll version returns all expected results", TestTaskWhenAllResultsAsync),
    ("CancellationToken cancels async import operation", TestCancellationAsync),
    ("Task exception can be caught by awaiting the task", TestTaskExceptionAsync),
    ("Shared counter fixed with Interlocked returns expected value", TestInterlockedCounter),
    ("Async background loop stops when cancellation is requested", TestAsyncBackgroundLoopStopsAsync),
    ("Fire-and-forget alternative returns awaitable Task", TestAwaitableNotificationAsync)
};

var passed = 0;

foreach ((string name, Func<Task> run) in tests)
{
    try
    {
        await run();
        passed++;
        Console.WriteLine($"PASS: {name}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"FAIL: {name}");
        Console.WriteLine($"      {ex.GetType().Name}: {ex.Message}");
    }
}

Console.WriteLine();
Console.WriteLine($"{passed}/{tests.Length} tests passed.");

if (passed != tests.Length)
{
    Environment.ExitCode = 1;
}

static async Task TestTaskBasedReportGenerationAsync()
{
    // Arrange / Act
    string report = await ReportGenerator.GenerateReportWithTaskAsync();

    // Assert
    AssertContains("Task report generated", report);
}

static async Task TestDashboardLoadingAsync()
{
    DashboardLoadResult result = await TaskDashboard.LoadSequentiallyAsync();

    AssertEqual(3, result.Data.Tasks.Count);
    AssertEqual(2, result.Data.Users.Count);
    AssertEqual(2, result.Data.Notifications.Count);
}

static async Task TestTaskWhenAllResultsAsync()
{
    DashboardLoadResult result = await TaskDashboard.LoadInParallelAsync();

    AssertCollectionContains("Deploy release", result.Data.Tasks);
    AssertCollectionContains("Ava", result.Data.Users);
    AssertCollectionContains("2 overdue tasks", result.Data.Notifications);
}

static async Task TestCancellationAsync()
{
    using var cancellationTokenSource = new CancellationTokenSource();
    cancellationTokenSource.CancelAfter(150);

    await AssertThrowsAsync<OperationCanceledException>(
        () => TaskImporter.ImportTasksAsync(cancellationTokenSource.Token));
}

static async Task TestTaskExceptionAsync()
{
    InvalidOperationException exception = await AssertThrowsAsync<InvalidOperationException>(
        TaskExceptionExamples.GenerateFailingReportAsync);

    AssertContains("failed", exception.Message);
}

static Task TestInterlockedCounter()
{
    const int workerCount = 4;
    const int incrementsPerWorker = 5_000;

    int counter = SharedCounterExamples.IncrementWithInterlocked(workerCount, incrementsPerWorker);

    AssertEqual(workerCount * incrementsPerWorker, counter);
    return Task.CompletedTask;
}

static async Task TestAsyncBackgroundLoopStopsAsync()
{
    using var cancellationTokenSource = new CancellationTokenSource();
    cancellationTokenSource.CancelAfter(120);

    await AssertThrowsAsync<OperationCanceledException>(
        () => AsyncBackgroundMonitor.RunAsync(TimeSpan.FromMilliseconds(30), cancellationTokenSource.Token));
}

static async Task TestAwaitableNotificationAsync()
{
    string result = await NotificationSender.SendCompletionNotificationAsync(99);

    AssertEqual("Notification sent for task 99", result);
}

static void AssertEqual<T>(T expected, T actual)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
    {
        throw new InvalidOperationException($"Expected '{expected}', got '{actual}'.");
    }
}

static void AssertContains(string expectedSubstring, string actual)
{
    if (!actual.Contains(expectedSubstring, StringComparison.Ordinal))
    {
        throw new InvalidOperationException($"Expected '{actual}' to contain '{expectedSubstring}'.");
    }
}

static void AssertCollectionContains<T>(T expected, IEnumerable<T> actual)
{
    if (!actual.Contains(expected))
    {
        throw new InvalidOperationException($"Expected collection to contain '{expected}'.");
    }
}

static async Task<TException> AssertThrowsAsync<TException>(Func<Task> action)
    where TException : Exception
{
    try
    {
        await action();
    }
    catch (TException ex)
    {
        return ex;
    }

    throw new InvalidOperationException($"Expected exception {typeof(TException).Name} was not thrown.");
}
