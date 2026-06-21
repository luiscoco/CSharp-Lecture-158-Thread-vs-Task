using System.Threading;

Console.WriteLine("Prompt 7 - Exception handling: Thread vs Task");
Console.WriteLine();

ShowSafeThreadExceptionHandling();
await ShowTaskExceptionHandlingAsync();

static void ShowSafeThreadExceptionHandling()
{
    Console.WriteLine("Safe Thread exception handling");

    // Unsafe version kept commented so the project remains stable:
    // var unsafeThread = new Thread(() => throw new InvalidOperationException("Thread report failed."));
    // unsafeThread.Start();
    // Exceptions inside raw threads do not flow naturally to the caller.

    var safeThread = new Thread(() =>
    {
        try
        {
            throw new InvalidOperationException("Thread report failed.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Thread caught its own exception: {ex.Message}");
        }
    });

    safeThread.Start();
    safeThread.Join();
    Console.WriteLine();
}

static async Task ShowTaskExceptionHandlingAsync()
{
    Console.WriteLine("Task exception handling");

    try
    {
        // Exceptions in tasks are captured by the Task.
        await Task.Run(() => throw new InvalidOperationException("Task report failed."));
    }
    catch (InvalidOperationException ex)
    {
        // Awaiting a faulted task rethrows the exception naturally.
        // This makes Task easier to reason about and test.
        Console.WriteLine($"Caller caught awaited Task exception: {ex.Message}");
    }
}
