Console.WriteLine("Prompt 6 - Task is not the same as Thread");
Console.WriteLine();

await AsyncWaitingOperationAsync();
await CpuBoundTaskRunOperationAsync();

static async Task AsyncWaitingOperationAsync()
{
    // A Task represents an operation.
    // A Thread represents an execution path.
    Console.WriteLine("Async waiting operation");
    Console.WriteLine($"Before await: thread {Environment.CurrentManagedThreadId}");

    // This async Task may not occupy a thread while waiting.
    await Task.Delay(700);

    // A Task may resume on a different thread.
    Console.WriteLine($"After await:  thread {Environment.CurrentManagedThreadId}");
    Console.WriteLine();
}

static async Task CpuBoundTaskRunOperationAsync()
{
    Console.WriteLine("CPU-bound Task.Run operation");

    await Task.Run(() =>
    {
        // Task.Run uses a ThreadPool thread to run CPU-bound work.
        // Task is about work composition, not direct thread ownership.
        Console.WriteLine($"Inside Task.Run: thread {Environment.CurrentManagedThreadId}");
        Thread.SpinWait(2_000_000);
    });
}
