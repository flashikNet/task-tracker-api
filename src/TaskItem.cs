namespace TaskTracker.Api;

public sealed record TaskItem(int Id, string Title, string? Description, bool IsCompleted);

public sealed record TaskInput(string? Title, string? Description, bool IsCompleted = false);

public sealed class TaskService
{
    private readonly Dictionary<int, TaskItem> _tasks = new();
    private int _nextId = 1;

    public IReadOnlyCollection<TaskItem> GetAll() => _tasks.Values.ToArray();

    public TaskItem? Get(int id) => _tasks.GetValueOrDefault(id);

    public bool TryCreate(TaskInput input, out TaskItem? task, out string? error)
    {
        if (!TryValidate(input, out error))
        {
            task = null;
            return false;
        }

        task = new TaskItem(_nextId++, input.Title!.Trim(), input.Description?.Trim(), input.IsCompleted);
        _tasks.Add(task.Id, task);
        return true;
    }

    public bool TryUpdate(int id, TaskInput input, out TaskItem? task, out string? error)
    {
        if (!TryValidate(input, out error))
        {
            task = null;
            return false;
        }

        if (!_tasks.ContainsKey(id))
        {
            task = null;
            error = "Task not found.";
            return false;
        }

        task = new TaskItem(id, input.Title!.Trim(), input.Description?.Trim(), input.IsCompleted);
        _tasks[id] = task;
        return true;
    }

    public bool Delete(int id) => _tasks.Remove(id);

    private static bool TryValidate(TaskInput input, out string? error)
    {
        if (string.IsNullOrWhiteSpace(input.Title))
        {
            error = "Title is required.";
            return false;
        }

        error = null;
        return true;
    }
}
