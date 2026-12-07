using TaskManager.Application.Ports;
using TaskManager.Domain;
using TaskStatus = TaskManager.Domain.TaskStatus;

namespace TaskManager.Infrastructure;

/// <summary>
/// An OUTBOUND adapter: implements the repository port with an in-memory list.
/// The application never sees this class — it only sees ITaskRepository.
/// Swap it for a SQL/Elastic/File implementation without touching a single
/// use case.
/// </summary>
public sealed class InMemoryTaskRepository : ITaskRepository
{
    private readonly Dictionary<TaskId, TaskItem> _store = new();

    public TaskItem? Find(TaskId id) =>
        _store.TryGetValue(id, out var task) ? task : null;

    public IReadOnlyList<TaskItem> List(Domain.TaskStatus? status) =>
        _store.Values
               .Where(t => status is null || t.Status == status)
               .OrderBy(t => t.CreatedAt)
               .ToList();

    public void Save(TaskItem task) => _store[task.Id] = task;
}
