using TaskManager.Domain;
using TaskStatus = TaskManager.Domain.TaskStatus;

namespace TaskManager.Application.Ports;

/// <summary>
/// INBOUND port (driving side): the set of use cases the application offers.
/// One method per use case, named after the business action — not after
/// tables, HTTP verbs, or repositories.
///
/// Adapters (API, CLI, worker, tests) call this interface.
/// Nothing outside the application knows the implementations.
/// </summary>
public interface ITaskManager
{
    TaskItem CreateTask(string title, string description);

    TaskItem StartTask(TaskId id);

    TaskItem CompleteTask(TaskId id);

    TaskItem AssignTask(TaskId id, string person);

    IReadOnlyList<TaskItem> ListTasks(Domain.TaskStatus? status = null);

    TaskItem GetTask(TaskId id);
}
