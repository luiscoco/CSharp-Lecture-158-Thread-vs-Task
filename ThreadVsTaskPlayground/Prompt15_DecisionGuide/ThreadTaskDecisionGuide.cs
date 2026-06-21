using System.Threading.Tasks;

Console.WriteLine("Prompt 15 - Thread, Task, async/await, or Parallel.ForEach");
Console.WriteLine();

ShowRareThreadExample();
await ShowTaskRunExampleAsync();
await ShowAsyncAwaitExampleAsync();
await ShowTaskWhenAllExampleAsync();
ShowParallelForEachExample();
DescribeBackgroundService();

static void ShowRareThreadExample()
{
    Console.WriteLine("Thread: use rarely for low-level scenarios that need direct thread control.");
    var thread = new Thread(() => Console.WriteLine($"Low-level monitor thread {Environment.CurrentManagedThreadId}"));
    thread.Start();
    thread.Join();
    Console.WriteLine();
}

static async Task ShowTaskRunExampleAsync()
{
    Console.WriteLine("Task.Run: use carefully for CPU-bound work that should move off the caller thread.");
    int score = await Task.Run(() =>
    {
        Thread.SpinWait(500_000);
        return 87;
    });
    Console.WriteLine($"Generated report score: {score}");
    Console.WriteLine();
}

static async Task ShowAsyncAwaitExampleAsync()
{
    Console.WriteLine("async/await: use for naturally asynchronous I/O-bound operations.");
    await Task.Delay(300);
    Console.WriteLine("Loaded task details from a simulated API.");
    Console.WriteLine();
}

static async Task ShowTaskWhenAllExampleAsync()
{
    Console.WriteLine("Task.WhenAll: use for independent asynchronous operations.");
    Task<string> tasks = LoadValueAsync("tasks");
    Task<string> users = LoadValueAsync("users");
    Task<string> notifications = LoadValueAsync("notifications");

    string[] values = await Task.WhenAll(tasks, users, notifications);
    Console.WriteLine(string.Join(", ", values));
    Console.WriteLine();
}

static void ShowParallelForEachExample()
{
    Console.WriteLine("Parallel.ForEach: use for CPU-bound data parallelism.");
    int[] reportIds = [1, 2, 3, 4];
    Parallel.ForEach(reportIds, reportId => Console.WriteLine($"Calculated report {reportId}"));
    Console.WriteLine();
}

static void DescribeBackgroundService()
{
    Console.WriteLine("BackgroundService: usually better for long-running loops in ASP.NET Core or worker services.");
    Console.WriteLine();
    Console.WriteLine("Warnings:");
    Console.WriteLine("- Do not wrap naturally async I/O in Task.Run.");
    Console.WriteLine("- Do not use Thread.Sleep in async code.");
    Console.WriteLine("- Do not create many dedicated threads for small jobs.");
    Console.WriteLine("- Do not ignore returned Task objects.");
}

static async Task<string> LoadValueAsync(string name)
{
    await Task.Delay(200);
    return name;
}
