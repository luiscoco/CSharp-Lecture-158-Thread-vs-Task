using System.Threading;

Console.WriteLine("Prompt 1 - Thread vs Task Playground");
Console.WriteLine($"Main flow starts on thread {Environment.CurrentManagedThreadId}");
Console.WriteLine();

RunManualThreadExample();
await RunTaskExampleAsync();
await RunAsyncAwaitExampleAsync();

static void RunManualThreadExample()
{
    Console.WriteLine("Manual Thread example");

    var workerThread = new Thread(() =>
    {
        // Thread is a lower-level execution unit. We create and start it manually.
        Console.WriteLine($"Thread example is running on thread {Environment.CurrentManagedThreadId}");
        Thread.Sleep(500);
        Console.WriteLine("Thread finished checking overdue tasks.");
    });

    workerThread.Start();
    workerThread.Join();
    Console.WriteLine();
}

static async Task RunTaskExampleAsync()
{
    Console.WriteLine("Task.Run example");

    // Task is a higher-level abstraction representing an operation.
    // Task.Run usually queues work to the ThreadPool instead of creating a dedicated thread.
    Task task = Task.Run(() =>
    {
        Console.WriteLine($"Task example is running on thread {Environment.CurrentManagedThreadId}");
        Thread.Sleep(500);
        Console.WriteLine("Task finished generating a summary report.");
    });

    await task;
    Console.WriteLine();
}

static async Task RunAsyncAwaitExampleAsync()
{
    Console.WriteLine("async/await example");

    // async/await works naturally with Task. Task.Delay represents asynchronous waiting.
    // Modern .NET code usually prefers Task over manually creating Thread objects.
    await SimulateSavingTaskAsync("Prepare lecture notes");

    Console.WriteLine("Async method was easy to compose and await.");
}

static async Task SimulateSavingTaskAsync(string title)
{
    Console.WriteLine($"Saving '{title}' on thread {Environment.CurrentManagedThreadId}");
    await Task.Delay(500);
    Console.WriteLine($"Saved '{title}' on thread {Environment.CurrentManagedThreadId}");
}
