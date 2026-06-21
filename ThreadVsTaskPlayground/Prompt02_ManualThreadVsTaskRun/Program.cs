using System.Threading;

Console.WriteLine("Prompt 2 - Manual Thread creation vs Task.Run");
Console.WriteLine($"Main flow thread: {Environment.CurrentManagedThreadId}");
Console.WriteLine();

GenerateReportWithThread();
await GenerateReportWithTaskAsync();

static void GenerateReportWithThread()
{
    Console.WriteLine("Generating report with Thread");

    var reportThread = new Thread(() =>
    {
        // Thread gives more direct control but also more responsibility.
        Console.WriteLine($"Manual Thread worker ID: {Environment.CurrentManagedThreadId}");
        Thread.Sleep(500);
        Console.WriteLine("Thread report completed.");
    });

    reportThread.Start();

    // Thread.Join blocks the caller until the thread finishes.
    reportThread.Join();
    Console.WriteLine("Main flow continued after Join.");
    Console.WriteLine();
}

static async Task GenerateReportWithTaskAsync()
{
    Console.WriteLine("Generating report with Task.Run");

    Task reportTask = Task.Run(() =>
    {
        // Task.Run queues work to the ThreadPool.
        Console.WriteLine($"Task.Run worker thread ID: {Environment.CurrentManagedThreadId}");
        Thread.Sleep(500);
        Console.WriteLine("Task report completed.");
    });

    // await does not block the calling thread in the same way as Thread.Join.
    // Task is easier to await, compose, cancel, and handle exceptions from.
    await reportTask;
    Console.WriteLine("Main flow continued after await.");
}
