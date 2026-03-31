using TinyTasker.Contracts.Models;

namespace TinyTasker.Extrinsic.TodoDb.Contracts;

/// <summary>
/// Defines persistence operations for to-do items backed by the todo database extrinsic.
/// </summary>
public interface ITodoItemRepository
{
    /// <summary>
    /// Gets a page of to-do items that match the supplied query.
    /// </summary>
    /// <param name="query">The query filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matching items and pagination metadata.</returns>
    Task<TodoPageResult> GetPageAsync(TodoQuery query, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a single to-do item by identifier.
    /// </summary>
    /// <param name="id">The to-do identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matching item when found.</returns>
    Task<TodoItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Adds a new to-do item.
    /// </summary>
    /// <param name="todoItem">The item to store.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    Task AddAsync(TodoItem todoItem, CancellationToken cancellationToken);

    /// <summary>
    /// Saves pending changes.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
