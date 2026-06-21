using System.Diagnostics;
using ThreadVsTaskPlayground.Examples;

Console.WriteLine("Prompt 13 - Task.WhenAll vs creating many Threads");
Console.WriteLine();

const int JobCount = 100;

var threadStopwatch = Stopwatch.StartNew();
ProcessJobsWithThreads(JobCount);
threadStopwatch.Stop();

var taskStopwatch = Stopwatch.StartNew();
IReadOnlyList<int> processedJobs = await BatchProcessor.ProcessJobsWithTasksAsync(JobCount);
taskStopwatch.Stop();

Console.WriteLine($"Manual Thread version processed {JobCount} jobs in {threadStopwatch.ElapsedMilliseconds} ms.");
Console.WriteLine($"Task.WhenAll version processed {processedJobs.Count} jobs in {taskStopwatch.ElapsedMilliseconds} ms.");

static void ProcessJobsWithThreads(int jobCount)
{
    Thread[] threads = Enumerable.Range(1, jobCount)
        .Select(jobId => new Thread(() =>
        {
            Thread.SpinWait(25_000);
            if (jobId == 0)
            {
                throw new InvalidOperationException("Impossible guard to keep the demo simple.");
            }
        }))
        .ToArray();

    foreach (Thread thread in threads)
    {
        thread.Start();
    }

    foreach (Thread thread in threads)
    {
        thread.Join();
    }
}

// Manually creating many threads is usually wasteful.
// The ThreadPool can reuse threads.
// Task-based code is easier to compose, and Task.WhenAll makes waiting for multiple operations simple.
// Performance results may vary depending on machine and workload.
