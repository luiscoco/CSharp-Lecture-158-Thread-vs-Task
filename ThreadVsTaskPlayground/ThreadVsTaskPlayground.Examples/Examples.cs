using System.Diagnostics;
using System.Threading;

namespace ThreadVsTaskPlayground.Examples;

public sealed record DashboardData(
    IReadOnlyList<string> Tasks,
    IReadOnlyList<string> Users,
    IReadOnlyList<string> Notifications);

public sealed record DashboardLoadResult(DashboardData Data, TimeSpan Elapsed);

public static class ReportGenerator
{
    public static string GenerateReportWithThread()
    {
        string result = "";

        var reportThread = new Thread(() =>
        {
            Thread.Sleep(100);
            result = $"Thread report generated on thread {Environment.CurrentManagedThreadId}";
        });

        reportThread.Start();
        reportThread.Join();

        return result;
    }

    public static async Task<string> GenerateReportWithTaskAsync()
    {
        return await Task.Run(() =>
        {
            Thread.Sleep(100);
            return $"Task report generated on thread {Environment.CurrentManagedThreadId}";
        });
    }
}

public static class TaskDashboard
{
    public static async Task<IReadOnlyList<string>> LoadTasksAsync()
    {
        await Task.Delay(100);
        return ["Design UI", "Review pull request", "Deploy release"];
    }

    public static async Task<IReadOnlyList<string>> LoadUsersAsync()
    {
        await Task.Delay(100);
        return ["Ava", "Ben"];
    }

    public static async Task<IReadOnlyList<string>> LoadNotificationsAsync()
    {
        await Task.Delay(100);
        return ["2 overdue tasks", "1 blocked task"];
    }

    public static async Task<DashboardLoadResult> LoadSequentiallyAsync()
    {
        var stopwatch = Stopwatch.StartNew();

        var tasks = await LoadTasksAsync();
        var users = await LoadUsersAsync();
        var notifications = await LoadNotificationsAsync();

        stopwatch.Stop();
        return new DashboardLoadResult(new DashboardData(tasks, users, notifications), stopwatch.Elapsed);
    }

    public static async Task<DashboardLoadResult> LoadInParallelAsync()
    {
        var stopwatch = Stopwatch.StartNew();

        Task<IReadOnlyList<string>> tasksTask = LoadTasksAsync();
        Task<IReadOnlyList<string>> usersTask = LoadUsersAsync();
        Task<IReadOnlyList<string>> notificationsTask = LoadNotificationsAsync();

        await Task.WhenAll(tasksTask, usersTask, notificationsTask);

        stopwatch.Stop();
        return new DashboardLoadResult(
            new DashboardData(await tasksTask, await usersTask, await notificationsTask),
            stopwatch.Elapsed);
    }
}

public static class BatchProcessor
{
    public static async Task<IReadOnlyList<int>> ProcessJobsWithTasksAsync(int jobCount)
    {
        Task<int>[] jobs = Enumerable.Range(1, jobCount)
            .Select(jobId => Task.Run(() =>
            {
                Thread.SpinWait(25_000);
                return jobId;
            }))
            .ToArray();

        return await Task.WhenAll(jobs);
    }
}

public static class TaskImporter
{
    public static async Task<int> ImportTasksAsync(CancellationToken cancellationToken)
    {
        var importedSteps = 0;

        for (var step = 1; step <= 5; step++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await Task.Delay(100, cancellationToken);
            importedSteps++;
        }

        return importedSteps;
    }
}

public static class TaskExceptionExamples
{
    public static Task GenerateFailingReportAsync()
    {
        return Task.Run(() => throw new InvalidOperationException("The task report failed."));
    }
}

public static class SharedCounterExamples
{
    public static int IncrementWithInterlocked(int workerCount, int incrementsPerWorker)
    {
        var counter = 0;

        Thread[] workers = Enumerable.Range(0, workerCount)
            .Select(_ => new Thread(() =>
            {
                for (var i = 0; i < incrementsPerWorker; i++)
                {
                    Interlocked.Increment(ref counter);
                }
            }))
            .ToArray();

        foreach (Thread worker in workers)
        {
            worker.Start();
        }

        foreach (Thread worker in workers)
        {
            worker.Join();
        }

        return counter;
    }
}

public static class AsyncBackgroundMonitor
{
    public static async Task<int> RunAsync(TimeSpan interval, CancellationToken cancellationToken)
    {
        var checks = 0;

        while (!cancellationToken.IsCancellationRequested)
        {
            checks++;
            await Task.Delay(interval, cancellationToken);
        }

        return checks;
    }
}

public static class NotificationSender
{
    public static async Task<string> SendCompletionNotificationAsync(int taskId)
    {
        await Task.Delay(50);
        return $"Notification sent for task {taskId}";
    }
}
