using TinyTasker.Contracts.Models;

namespace TinyTasker.Contracts;

/// <summary>
/// Exposes application use cases for to-do items.
/// </summary>
public interface ITodoItemService
{
    /// <summary>
    /// Gets a single to-do item by identifier.
    /// </summary>
    /// <param name="id">The to-do identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matching item.</returns>
    Task<TodoItemResult> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a page of todo items and summary information.
    /// </summary>
    /// <param name="query">The list filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The paged dataset.</returns>
    Task<TodoListPageResult> GetListPageAsync(TodoQuery query, CancellationToken cancellationToken);

    /// <summary>
    /// Creates a new to-do item.
    /// </summary>
    /// <param name="request">The creation request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created item.</returns>
    Task<TodoItemResult> CreateAsync(CreateTodoItemRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Updates an existing to-do item.
    /// </summary>
    /// <param name="id">The to-do identifier.</param>
    /// <param name="request">The update request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated item.</returns>
    Task<TodoItemResult> UpdateAsync(Guid id, UpdateTodoItemRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Toggles the completion state of a to-do item.
    /// </summary>
    /// <param name="id">The to-do identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated item.</returns>
    Task<TodoItemResult> ToggleCompletionAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Archives a to-do item.
    /// </summary>
    /// <param name="id">The to-do identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated item.</returns>
    Task<TodoItemResult> ArchiveAsync(Guid id, CancellationToken cancellationToken);
}
