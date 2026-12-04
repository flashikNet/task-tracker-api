using TaskTracker.Api;

var service = new TaskService();
Check(service.TryCreate(new TaskInput("  Buy milk  ", "  2 liters "), out var created, out _), "create valid task");
Check(created is { Id: 2, Title: "Buy milk", Description: "2 liters", IsCompleted: false }, "trim fields and assign defaults");
Check(service.GetAll().Count == 1 && service.Get(1) == created, "read created task");
Check(!service.TryCreate(new TaskInput("   ", null), out _, out var validationError) && validationError == "Title is required.", "reject empty title");
Check(!service.TryUpdate(99, new TaskInput("Missing", null), out _, out var missingError) && missingError == "Task not found.", "reject unknown task id");
Check(service.TryUpdate(1, new TaskInput("Buy tea", null, true), out var updated, out _) && updated is { Title: "Buy tea", IsCompleted: true }, "update task");
Check(service.Delete(1) && service.Get(1) is null, "delete task");
Check(!service.Delete(99), "deleting unknown task reports failure");

Console.WriteLine("All 8 checks passed.");

static void Check(bool condition, string name)
{
    if (!condition)
        throw new InvalidOperationException($"FAILED: {name}");
    Console.WriteLine($"PASS: {name}");
}
