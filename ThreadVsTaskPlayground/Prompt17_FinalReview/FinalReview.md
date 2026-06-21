# Prompt 17 - Final Review

## Concise Review

- Raw `Thread` examples are clearly marked as low-level and are kept small.
- `Task` is shown as a higher-level operation abstraction, usually backed by the ThreadPool for `Task.Run`.
- `async`/`await` examples use `Task.Delay` for asynchronous waiting and return `Task` or `Task<T>`.
- `Thread.Sleep` is only used in blocking demos and comments explain why it blocks the current thread.
- Exception examples keep unsafe raw-thread code commented and show the safe alternative.
- Cancellation uses `CancellationToken`, `CancelAfter`, and `OperationCanceledException`.
- Shared counter examples show the race condition, then fix it with `lock` and `Interlocked`.
- Fire-and-forget examples are clearly marked risky and safer awaitable alternatives are provided.
- Performance comments are intentionally softened because timing results vary by machine and workload.

## Naming Improvements

- Use domain names such as `TaskDashboard`, `ReportGenerator`, `TaskImporter`, and `NotificationSender`.
- Use method names that teach intent: `LoadInParallelAsync`, `GenerateReportWithTaskAsync`, `IncrementWithInterlocked`.
- Keep raw-thread methods explicit: `GenerateReportWithThread`, `RunThreadMonitorDemoAsync`.

## Teaching Notes

- Start with Prompt 1 and Prompt 2 to build the mental model.
- Use Prompt 3 before advanced async composition so students understand blocking vs asynchronous waiting.
- Use Prompt 6 to correct the common misconception that a `Task` is the same as a `Thread`.
- Prompt 9 should be taught as an advanced option, not a default pattern.
- For production long-running work in ASP.NET Core or worker services, prefer `BackgroundService` or hosted services over manually managed loops.

## Plain-English Explanation

A `Thread` is an execution path controlled at a low level. If you create one manually, you are responsible for starting it, waiting for it, handling exceptions inside it, stopping it safely, and protecting shared state.

A `Task` represents an operation. It may use a ThreadPool thread for CPU-bound work, or it may represent asynchronous waiting that does not keep a thread busy. `Task` works naturally with `async`/`await`, cancellation, exception propagation, and composition with APIs such as `Task.WhenAll`.

Modern .NET code usually prefers `Task` and `async`/`await` unless there is a specific low-level reason to manage a raw `Thread`.
