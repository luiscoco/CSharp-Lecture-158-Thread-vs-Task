using ThreadVsTaskPlayground.Examples;

Console.WriteLine("Prompt 8 - CancellationToken");
Console.WriteLine();

using var cancellationTokenSource = new CancellationTokenSource();
cancellationTokenSource.CancelAfter(250);

try
{
    int importedSteps = await TaskImporter.ImportTasksAsync(cancellationTokenSource.Token);
    Console.WriteLine($"Imported {importedSteps} task batches.");
}
catch (OperationCanceledException)
{
    Console.WriteLine("Task import was canceled cooperatively.");
}

// Cancellation is cooperative: code must observe the CancellationToken.
// Pass the CancellationToken down to async operations such as Task.Delay.
// Tasks can transition to a canceled state when OperationCanceledException is thrown for the token.
// This is safer than trying to kill a thread.
//
// Old thread APIs such as Thread.Abort are not the modern recommended approach.
// Stopping a thread externally can leave shared state inconsistent and resources half-cleaned-up.
