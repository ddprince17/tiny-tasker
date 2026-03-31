namespace TinyTasker.Contracts.Models;

/// <summary>
/// Represents query filters for listing to-do items.
/// </summary>
public sealed record TodoQuery(
    string? Search = null,
    IReadOnlyCollection<TodoStatus>? Statuses = null,
    TodoPriority? Priority = null,
    bool IncludeArchived = false,
    int PageSize = 10,
    TodoCursor? Cursor = null,
    DateOnly? CurrentDate = null);
