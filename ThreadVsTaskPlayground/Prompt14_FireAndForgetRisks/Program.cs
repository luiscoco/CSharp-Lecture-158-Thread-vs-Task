using ThreadVsTaskPlayground.Examples;

Console.WriteLine("Prompt 14 - Fire-and-forget risks");
Console.WriteLine();

// Risky Thread fire-and-forget example:
// new Thread(() => SendNotificationThatMayFail(42)).Start();
//
// Risky Task fire-and-forget example:
// _ = Task.Run(() => SendNotificationThatMayFail(42));
//
// Unobserved failures are dangerous. Fire-and-forget can hide exceptions.
// Application shutdown can also stop background work unexpectedly.

string result = await SendNotificationSafelyAsync(42);
Console.WriteLine(result);

await SendNotificationWithExplicitLoggingAsync(43);

static async Task<string> SendNotificationSafelyAsync(int taskId)
{
    // Returning Task makes code testable and reliable because callers can await completion.
    return await NotificationSender.SendCompletionNotificationAsync(taskId);
}

static async Task SendNotificationWithExplicitLoggingAsync(int taskId)
{
    try
    {
        string result = await NotificationSender.SendCompletionNotificationAsync(taskId);
        Console.WriteLine(result);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Notification failed and was logged: {ex.Message}");
    }
}

static void SendNotificationThatMayFail(int taskId)
{
    throw new InvalidOperationException($"Could not send notification for task {taskId}.");
}

// In ASP.NET Core, proper background services are preferred for durable background processing.
