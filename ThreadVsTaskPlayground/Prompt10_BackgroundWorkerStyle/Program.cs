using System.Threading;

Console.WriteLine("Prompt 10 - Thread loop vs async loop");
Console.WriteLine();

await RunThreadMonitorDemoAsync();
await RunAsyncMonitorDemoAsync();

static async Task RunThreadMonitorDemoAsync()
{
    Console.WriteLine("Manual Thread monitoring loop");
    using var cancellationTokenSource = new CancellationTokenSource();

    var monitorThread = new Thread(() =>
    {
        while (!cancellationTokenSource.Token.IsCancellationRequested)
        {
            Console.WriteLine($"Thread monitor checked overdue tasks on thread {Environment.CurrentManagedThreadId}");

            // Thread.Sleep blocks a thread while sleeping.
            Thread.Sleep(300);
        }
    });

    monitorThread.Start();
    await Task.Delay(1_000);
    cancellationTokenSource.Cancel();
    monitorThread.Join();
    Console.WriteLine("Thread monitor stopped.");
    Console.WriteLine();
}

static async Task RunAsyncMonitorDemoAsync()
{
    Console.WriteLine("Async monitoring loop");
    using var cancellationTokenSource = new CancellationTokenSource();
    cancellationTokenSource.CancelAfter(1_000);

    try
    {
        while (!cancellationTokenSource.Token.IsCancellationRequested)
        {
            Console.WriteLine($"Async monitor checked overdue tasks on thread {Environment.CurrentManagedThreadId}");

            // Async loops are easier to cancel and compose.
            // Task.Delay works naturally with CancellationToken.
            await Task.Delay(300, cancellationTokenSource.Token);
        }
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine("Async monitor stopped.");
    }

    // Modern .NET services usually prefer async loops or hosted services.
}
