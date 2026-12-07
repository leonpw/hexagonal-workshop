namespace TaskManager.Domain;

/// <summary>
/// The aggregate root of the Task module. All business rules live here.
///
/// Rules:
///  - a task starts life in <see cref="TaskStatus.Todo"/>;
///  - only a Todo task can be started;
///  - only an InProgress task can be completed;
///  - a Done task can never be reassigned.
///
/// Note what is NOT here: persistence, validation attributes, serialisation,
/// logging, HTTP. This class compiles with zero dependencies.
/// </summary>
public sealed class TaskItem
{
    public TaskId Id { get; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public TaskStatus Status { get; private set; }
    public string? AssignedTo { get; private set; }
    public DateTimeOffset CreatedAt { get; }

    private TaskItem(TaskId id, string title, string description, DateTimeOffset createdAt)
    {
        Id = id;
        Title = title;
        Description = description;
        Status = TaskStatus.Todo;
        CreatedAt = createdAt;
    }

    public static TaskItem Create(string title, string description)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainRuleException("A task needs a title.");

        return new TaskItem(TaskId.New(), title.Trim(), description?.Trim() ?? string.Empty, DateTimeOffset.UtcNow);
    }

    public void Start()
    {
        if (Status != TaskStatus.Todo)
            throw new DomainRuleException($"Only a task in Todo can be started (current status: {Status}).");

        Status = TaskStatus.InProgress;
    }

    public void Complete()
    {
        if (Status != TaskStatus.InProgress)
            throw new DomainRuleException($"Only an InProgress task can be completed (current status: {Status}).");

        Status = TaskStatus.Done;
    }

    public void Assign(string person)
    {
        if (Status == TaskStatus.Done)
            throw new DomainRuleException("A completed task can no longer be reassigned.");

        if (string.IsNullOrWhiteSpace(person))
            throw new DomainRuleException("An assignee is required.");

        AssignedTo = person.Trim();
    }
}
