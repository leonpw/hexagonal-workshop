namespace TaskManager.Domain;

/// <summary>
/// Thrown when a business rule is violated. Adapters decide how to translate it
/// (HTTP 409, CLI error message, ...); the domain itself stays technology-free.
/// </summary>
public sealed class DomainRuleException : Exception
{
    public DomainRuleException(string message) : base(message) { }
}

/// <summary>Thrown by use cases when a referenced task does not exist.</summary>
public sealed class TaskNotFoundException : Exception
{
    public TaskNotFoundException(TaskId id) : base($"Task '{id.Value}' was not found.") { }
}
