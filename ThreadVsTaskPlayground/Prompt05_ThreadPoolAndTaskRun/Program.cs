Console.WriteLine("Prompt 5 - ThreadPool and Task.Run");
Console.WriteLine();

IEnumerable<Task> operations = Enumerable.Range(1, 8)
    .Select(operationId => Task.Run(() =>
    {
        // Task.Run queues work to the ThreadPool.
        // The ThreadPool reuses worker threads, so creating many dedicated Thread objects is usually expensive.
        Console.WriteLine(
            $"Operation {operationId}: Task.CurrentId={Task.CurrentId?.ToString() ?? "n/a"}, " +
            $"thread={Environment.CurrentManagedThreadId}");

        Thread.SpinWait(1_000_000);
    }));

// Task is a unit of work, not a thread.
// Several tasks may run on different threads or reuse the same ThreadPool threads.
await Task.WhenAll(operations);

Console.WriteLine("All short CPU-bound operations finished.");
