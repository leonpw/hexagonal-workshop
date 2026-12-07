using TaskManager.Domain;
using TaskStatus = TaskManager.Domain.TaskStatus;

namespace TaskManager.Application.Ports;

/// <summary>
/// OUTBOUND port (driven side): what the application needs from the world.
/// Declared by the application, implemented by infrastructure.
///
/// Dependency inversion in one picture: the arrows point inward.
/// The adapter project references this interface; the interface does not
/// know about SQL, files, or queues.
/// </summary>
public interface ITaskRepository
{
    TaskItem? Find(TaskId id);

    IReadOnlyList<TaskItem> List(Domain.TaskStatus? status);

    void Save(TaskItem task);
}
