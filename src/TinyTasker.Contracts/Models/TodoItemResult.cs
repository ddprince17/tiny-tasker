namespace TinyTasker.Contracts.Models;

/// <summary>
/// Represents a to-do item projection returned from the core service layer.
/// </summary>
public sealed record TodoItemResult(
    Guid Id,
    string Title,
    string? Description,
    DateOnly? DueDate,
    TodoPriority Priority,
    TodoStatus Status,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc,
    DateTimeOffset? CompletedAtUtc,
    bool IsOverdue);
