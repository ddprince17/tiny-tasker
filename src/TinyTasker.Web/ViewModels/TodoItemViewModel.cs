using TinyTasker.Contracts.Models;

namespace TinyTasker.Web.ViewModels;

/// <summary>
/// Represents a to-do item returned by the web API.
/// </summary>
public sealed record TodoItemViewModel(
    Guid Id,
    string Title,
    string? Description,
    DateOnly? DueDate,
    TodoPriority Priority,
    TodoStatus Status,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc,
    DateTimeOffset? CompletedAtUtc,
    bool IsOverdue)
{
    /// <summary>
    /// Maps a core service result to a web API view model.
    /// </summary>
    public static TodoItemViewModel FromResult(TodoItemResult result) =>
        new(
            result.Id,
            result.Title,
            result.Description,
            result.DueDate,
            result.Priority,
            result.Status,
            result.CreatedAtUtc,
            result.UpdatedAtUtc,
            result.CompletedAtUtc,
            result.IsOverdue);
}
