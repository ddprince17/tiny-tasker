namespace TinyTasker.Contracts.Models;

/// <summary>
/// Represents the dataset returned from the core service layer for the todo list screen.
/// </summary>
public sealed record TodoListPageResult(
    IReadOnlyList<TodoItemResult> Items,
    TodoSummaryResult Summary,
    string? NextCursor);
