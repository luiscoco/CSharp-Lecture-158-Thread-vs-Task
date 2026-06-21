using ThreadVsTaskPlayground.Examples;

Console.WriteLine("Prompt 4 - async/await with Task");
Console.WriteLine();

var sequential = await TaskDashboard.LoadSequentiallyAsync();
PrintResult("Sequential awaits", sequential);

var parallel = await TaskDashboard.LoadInParallelAsync();
PrintResult("Task.WhenAll", parallel);

static void PrintResult(string label, DashboardLoadResult result)
{
    Console.WriteLine(label);
    Console.WriteLine($"Elapsed: {result.Elapsed.TotalMilliseconds:N0} ms");
    Console.WriteLine($"Tasks: {string.Join(", ", result.Data.Tasks)}");
    Console.WriteLine($"Users: {string.Join(", ", result.Data.Users)}");
    Console.WriteLine($"Notifications: {string.Join(", ", result.Data.Notifications)}");
    Console.WriteLine();
}

// async methods return Task or Task<T>.
// await unwraps the result from Task<T>.
// Task.WhenAll composes several independent tasks.
// This style is much harder with raw Thread because you must coordinate completion and results manually.
