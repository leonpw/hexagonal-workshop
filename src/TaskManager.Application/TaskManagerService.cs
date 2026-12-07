using TaskManager.Application.Ports;
using TaskManager.Domain;
using TaskStatus = TaskManager.Domain.TaskStatus;

namespace TaskManager.Application;

/// <summary>
/// The inbound port implementation: one class, one use case each.
///
/// Responsibilities of a use-case handler:
///  - load / persist via the outbound port;
///  - orchestrate domain objects;
///  - translate domain exceptions into results the caller understands.
///
/// NO domain rules live here (they live in <see cref="TaskItem"/>),
/// and NO technology lives here (no SQL, no HTTP — that is the adapters' job).
/// </summary>
public sealed class TaskManagerService : ITaskManager
{
    private readonly ITaskRepository _repository;

    public TaskManagerService(ITaskRepository repository)
    {
        _repository = repository;
    }

    public TaskItem CreateTask(string title, string description)
    {
        var task = TaskItem.Create(title, description); // rules enforced by the domain
        _repository.Save(task);
        return task;
    }

    public TaskItem StartTask(TaskId id) => Mutate(id, task => task.Start());

    public TaskItem CompleteTask(TaskId id) => Mutate(id, task => task.Complete());

    public TaskItem AssignTask(TaskId id, string person) => Mutate(id, task => task.Assign(person));

    public IReadOnlyList<TaskItem> ListTasks(Domain.TaskStatus? status = null) =>
        _repository.List(status);

    public TaskItem GetTask(TaskId id) =>
        _repository.Find(id) ?? throw new TaskNotFoundException(id);

    private TaskItem Mutate(TaskId id, Action<TaskItem> rule)
    {
        var task = _repository.Find(id) ?? throw new TaskNotFoundException(id);
        rule(task);
        _repository.Save(task);
        return task;
    }
}
