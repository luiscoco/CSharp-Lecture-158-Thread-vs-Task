Console.WriteLine("Prompt 3 - Thread.Sleep vs Task.Delay");
Console.WriteLine();

RetryWithThreadSleep();
await RetryWithTaskDelayAsync();

static void RetryWithThreadSleep()
{
    Console.WriteLine("Retry with Thread.Sleep");
    Console.WriteLine($"Before wait: {DateTimeOffset.Now:HH:mm:ss.fff}, thread {Environment.CurrentManagedThreadId}");

    // Thread.Sleep blocks the current thread. The thread cannot do other work while sleeping.
    // This may be acceptable in tiny demos, but avoid it in production async workflows.
    Thread.Sleep(700);

    Console.WriteLine($"After wait:  {DateTimeOffset.Now:HH:mm:ss.fff}, thread {Environment.CurrentManagedThreadId}");
    Console.WriteLine("Retrying task processing after a blocking wait.");
    Console.WriteLine();
}

static async Task RetryWithTaskDelayAsync()
{
    Console.WriteLine("Retry with Task.Delay");
    Console.WriteLine($"Before wait: {DateTimeOffset.Now:HH:mm:ss.fff}, thread {Environment.CurrentManagedThreadId}");

    // Task.Delay represents an asynchronous wait.
    // It does not keep a thread busy while waiting, which is better for scalable async code.
    await Task.Delay(700);

    Console.WriteLine($"After wait:  {DateTimeOffset.Now:HH:mm:ss.fff}, thread {Environment.CurrentManagedThreadId}");
    Console.WriteLine("Retrying task processing after an asynchronous wait.");
}
