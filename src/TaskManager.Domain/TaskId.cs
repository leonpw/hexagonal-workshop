namespace TaskManager.Domain;

/// <summary>
/// Identifier for a task. A record struct: value semantics, no behaviour, no framework.
/// The domain knows nothing about HTTP, JSON, EF Core, or databases.
/// </summary>
public readonly record struct TaskId(Guid Value)
{
    public static TaskId New() => new(Guid.NewGuid());

    /// <summary>
    /// Parses a user-supplied id. Throws <see cref="FormatException"/> when the
    /// string is not a Guid — adapters are expected to catch that and turn it
    /// into something friendly (HTTP 400 / CLI usage message).
    /// </summary>
    public static TaskId From(string raw) => new(Guid.Parse(raw));
}
