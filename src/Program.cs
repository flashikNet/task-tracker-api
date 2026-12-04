using TaskTracker.Api;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<TaskService>();
var app = builder.Build();

app.MapGet("/", () => Results.Ok(new { name = "Task Tracker API", endpoints = new[] { "GET /tasks", "POST /tasks", "GET /tasks/{id}", "PUT /tasks/{id}", "DELETE /tasks/{id}" } }));
app.MapGet("/tasks", (TaskService tasks) => Results.Ok(tasks.GetAll()));
app.MapGet("/tasks/{id:int}", (int id, TaskService tasks) =>
    tasks.Get(id) is { } task ? Results.Ok(task) : Results.NotFound(new { error = "Task not found." }));
app.MapPost("/tasks", (TaskInput? input, TaskService tasks) =>
{
    if (input is null)
        return Results.BadRequest(new { error = "Request body is required." });
    return tasks.TryCreate(input, out var task, out var error)
        ? Results.Created($"/tasks/{task!.Id}", task)
        : Results.BadRequest(new { error });
});
app.MapPut("/tasks/{id:int}", (int id, TaskInput? input, TaskService tasks) =>
{
    if (input is null)
        return Results.BadRequest(new { error = "Request body is required." });
    if (tasks.Get(id) is null)
        return Results.NotFound(new { error = "Task not found." });
    return tasks.TryUpdate(id, input, out var task, out var error)
        ? Results.Ok(task)
        : Results.BadRequest(new { error });
});
app.MapDelete("/tasks/{id:int}", (int id, TaskService tasks) =>
    tasks.Delete(id) ? Results.NoContent() : Results.NotFound(new { error = "Task not found." }));

app.Run();
