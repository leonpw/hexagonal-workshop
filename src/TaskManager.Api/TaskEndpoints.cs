using System.Net.Http.Json;
using TaskManager.Application.Ports;
using TaskManager.Domain;
using TaskStatus = TaskManager.Domain.TaskStatus;

namespace TaskManager.Api;

/// <summary>
/// An INBOUND adapter: HTTP is a translation layer, nothing more.
/// Every endpoint marshals its request into a port call and maps the
/// result (or a domain exception) onto HTTP. No business rules in here.
/// </summary>
public static class TaskEndpoints
{
    public static IEndpointRouteBuilder MapTaskEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/tasks");

        group.MapGet("/", (ITaskManager tasks, TaskStatus? status) =>
            Results.Ok(tasks.ListTasks(status)));

        group.MapGet("/{id}", (ITaskManager tasks, string id) =>
        {
            if (!Guid.TryParse(id, out var guid))
                return Results.BadRequest(new { error = $"'{id}' is not a Guid." });
            try
            {
                return Results.Ok(tasks.GetTask(new TaskId(guid)));
            }
            catch (TaskNotFoundException)
            {
                return Results.NotFound();
            }
        });

        group.MapPost("/", (ITaskManager tasks, CreateTaskRequest request) =>
        {
            try
            {
                var task = tasks.CreateTask(request.Title, request.Description ?? string.Empty);
                return Results.Created($"/api/tasks/{task.Id.Value}", task);
            }
            catch (DomainRuleException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        group.MapPost("/{id}/start", (ITaskManager tasks, string id) =>
            Mutate(tasks, id, t => t.Start()));

        group.MapPost("/{id}/complete", (ITaskManager tasks, string id) =>
            Mutate(tasks, id, t => t.Complete()));

        group.MapPost("/{id}/assign", (ITaskManager tasks, string id, AssignRequest request) =>
            Mutate(tasks, id, t => t.Assign(request.Person)));

        return app;
    }

    private static TaskId ParseId(string id) =>
        Guid.TryParse(id, out var guid)
            ? new TaskId(guid)
            : throw new UnknownIdException(id);

    /// <summary>Bad input (malformed id) — the adapter maps this to HTTP 400.</summary>
    public sealed class UnknownIdException : Exception
    {
        public UnknownIdException(string id) : base($"'{id}' is not a Guid.") { }
    }

    private static IResult Mutate(ITaskManager tasks, string id, Action<TaskItem> rule)
    {
        try
        {
            var task = tasks.GetTask(ParseId(id));
            rule(task);
            return Results.Ok(task);
        }
        catch (TaskNotFoundException)
        {
            return Results.NotFound();
        }
        catch (UnknownIdException ex)
        {
            return Results.BadRequest(new { error = ex.Message });
        }
        catch (DomainRuleException ex)
        {
            return Results.Conflict(new { error = ex.Message });
        }
    }

    public record CreateTaskRequest(string Title, string? Description);
    public record AssignRequest(string Person);
}
