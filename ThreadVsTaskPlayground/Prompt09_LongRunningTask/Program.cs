Console.WriteLine("Prompt 9 - TaskCreationOptions.LongRunning");
Console.WriteLine();

Task normalTask = Task.Run(() =>
{
    // Task.Run is good for normal short CPU-bound work.
    Console.WriteLine($"Normal Task.Run thread: {Environment.CurrentManagedThreadId}");
    Thread.Sleep(300);
});

Task longRunningTask = Task.Factory.StartNew(
    () =>
    {
        // LongRunning is a hint to the scheduler.
        // Depending on the scheduler, it may create a dedicated thread.
        // Do not use this casually; most application code should not start long-running tasks without a clear reason.
        Console.WriteLine($"LongRunning task thread: {Environment.CurrentManagedThreadId}");
        Thread.Sleep(700);
    },
    CancellationToken.None,
    TaskCreationOptions.LongRunning,
    TaskScheduler.Default);

await Task.WhenAll(normalTask, longRunningTask);
Console.WriteLine("Both examples completed.");
