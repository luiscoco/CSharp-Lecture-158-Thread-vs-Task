Console.WriteLine("Prompt 11 - UI-style responsiveness explanation");
Console.WriteLine();

BlockingUiStyleSave();
await NonBlockingUiStyleSaveAsync();

static void BlockingUiStyleSave()
{
    Console.WriteLine("Blocking save started.");

    // Imagine this runs on a UI thread.
    // In UI apps, blocking the UI thread freezes the interface.
    Thread.Sleep(700);

    Console.WriteLine("Blocking save finished.");
    Console.WriteLine();
}

static async Task NonBlockingUiStyleSaveAsync()
{
    Console.WriteLine("Async save started.");

    // await allows a UI thread to return to processing messages while the operation waits.
    // Console apps do not show UI freezing, but the concept still matters.
    // This is one reason Task-based async programming is preferred.
    await Task.Delay(700);

    Console.WriteLine("Async save finished.");
}
