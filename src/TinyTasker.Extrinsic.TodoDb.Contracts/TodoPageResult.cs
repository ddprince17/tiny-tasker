using TinyTasker.Contracts.Models;

namespace TinyTasker.Extrinsic.TodoDb.Contracts;

/// <summary>
/// Represents the page returned from the todo database extrinsic.
/// </summary>
/// <param name="Items">The page of items.</param>
/// <param name="Summary">The summary values for the filtered dataset.</param>
/// <param name="NextCursor">The cursor for the next page when available.</param>
public sealed record TodoPageResult(
    IReadOnlyList<TodoItem> Items,
    TodoSummaryResult Summary,
    TodoCursor? NextCursor);
