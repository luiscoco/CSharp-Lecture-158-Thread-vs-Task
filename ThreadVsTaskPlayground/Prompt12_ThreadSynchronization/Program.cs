Console.WriteLine("Prompt 12 - Thread synchronization with lock");
Console.WriteLine();

const int WorkerCount = 4;
const int IncrementsPerWorker = 25_000;
int expected = WorkerCount * IncrementsPerWorker;

Console.WriteLine($"Expected counter value: {expected}");
Console.WriteLine($"Broken counter:       {RunBrokenCounter(WorkerCount, IncrementsPerWorker)}");
Console.WriteLine($"lock counter:         {RunCounterWithLock(WorkerCount, IncrementsPerWorker)}");
Console.WriteLine($"Interlocked counter:  {RunCounterWithInterlocked(WorkerCount, IncrementsPerWorker)}");

static int RunBrokenCounter(int workerCount, int incrementsPerWorker)
{
    var counter = 0;

    // Race condition: multiple threads update shared mutable state without synchronization.
    Thread[] workers = CreateWorkers(workerCount, () =>
    {
        for (var i = 0; i < incrementsPerWorker; i++)
        {
            counter++;
        }
    });

    StartAndJoin(workers);
    return counter;
}

static int RunCounterWithLock(int workerCount, int incrementsPerWorker)
{
    var counter = 0;
    object gate = new();

    Thread[] workers = CreateWorkers(workerCount, () =>
    {
        for (var i = 0; i < incrementsPerWorker; i++)
        {
            // lock protects the shared mutable state so only one thread enters at a time.
            lock (gate)
            {
                counter++;
            }
        }
    });

    StartAndJoin(workers);
    return counter;
}

static int RunCounterWithInterlocked(int workerCount, int incrementsPerWorker)
{
    var counter = 0;

    Thread[] workers = CreateWorkers(workerCount, () =>
    {
        for (var i = 0; i < incrementsPerWorker; i++)
        {
            // Interlocked.Increment performs this single update as an atomic operation.
            Interlocked.Increment(ref counter);
        }
    });

    StartAndJoin(workers);
    return counter;
}

static Thread[] CreateWorkers(int workerCount, ThreadStart action)
{
    return Enumerable.Range(0, workerCount)
        .Select(_ => new Thread(action))
        .ToArray();
}

static void StartAndJoin(IEnumerable<Thread> workers)
{
    Thread[] workerArray = workers.ToArray();

    foreach (Thread worker in workerArray)
    {
        worker.Start();
    }

    foreach (Thread worker in workerArray)
    {
        worker.Join();
    }
}

// Low-level threading requires careful synchronization whenever threads share mutable data.
