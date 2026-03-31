namespace TinyTasker.Contracts.Models;

/// <summary>
/// Represents a task tracked by the application.
/// </summary>
public sealed class TodoItem
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TodoItem"/> class.
    /// </summary>
    public TodoItem()
    {
    }

    /// <summary>
     /// Gets the unique identifier.
     /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets the task title.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets the optional task description.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets the due date when defined.
    /// </summary>
    public DateOnly? DueDate { get; set; }

    /// <summary>
    /// Gets the task priority.
    /// </summary>
    public TodoPriority Priority { get; set; }

    /// <summary>
    /// Gets the current workflow status.
    /// </summary>
    public TodoStatus Status { get; set; }

    /// <summary>
    /// Gets the creation timestamp in UTC.
    /// </summary>
    public DateTimeOffset CreatedAtUtc { get; set; }

    /// <summary>
    /// Gets the last update timestamp in UTC.
    /// </summary>
    public DateTimeOffset UpdatedAtUtc { get; set; }

    /// <summary>
    /// Gets the completion timestamp in UTC when the item is completed.
    /// </summary>
    public DateTimeOffset? CompletedAtUtc { get; set; }
}
