using System.Text;
using Microsoft.AspNetCore.Mvc;
using TinyTasker.Contracts;
using TinyTasker.Contracts.Models;
using TinyTasker.Web.ViewModels;

namespace TinyTasker.Web.Controllers;

/// <summary>
/// Exposes the to-do management API.
/// </summary>
[ApiController]
[Route("api/todo-items")]
public sealed class TodoItemsController(ITodoItemService todoItemService) : ControllerBase
{
    /// <summary>
    /// The named route for the collection endpoint.
    /// </summary>
    public const string CollectionRouteName = "TodoItems.Collection";

    /// <summary>
    /// Gets a to-do item by identifier.
    /// </summary>
    /// <param name="id">The to-do identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requested item.</returns>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TodoItemViewModel), StatusCodes.Status200OK)]
    public async Task<ActionResult<TodoItemViewModel>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var todoItem = await todoItemService.GetByIdAsync(id, cancellationToken);
        return Ok(TodoItemViewModel.FromResult(todoItem));
    }

    /// <summary>
    /// Gets a paged todo list dataset.
    /// </summary>
    /// <param name="search">The search query.</param>
    /// <param name="statuses">The status filters.</param>
    /// <param name="priority">The priority filter.</param>
    /// <param name="includeArchived">Whether archived items should be included.</param>
    /// <param name="pageSize">The number of records to return.</param>
    /// <param name="cursor">The keyset pagination cursor.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The paged dataset.</returns>
    [HttpGet(Name = CollectionRouteName)]
    [ProducesResponseType(typeof(TodoListPageViewModel), StatusCodes.Status200OK)]
    public async Task<ActionResult<TodoListPageViewModel>> GetAsync(
        [FromQuery] string? search,
        [FromQuery] TodoStatus[]? statuses,
        [FromQuery] TodoPriority? priority,
        [FromQuery] bool includeArchived = false,
        CancellationToken cancellationToken = default,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? cursor = null)
    {
        var page = await todoItemService.GetListPageAsync(
            new TodoQuery(search, statuses, priority, includeArchived, pageSize, DecodeCursor(cursor)),
            cancellationToken);

        return Ok(TodoListPageViewModel.FromResult(page));
    }

    /// <summary>
    /// Creates a new to-do item.
    /// </summary>
    /// <param name="request">The creation request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created item.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(TodoItemViewModel), StatusCodes.Status201Created)]
    public async Task<ActionResult<TodoItemViewModel>> CreateAsync(
        [FromBody] CreateTodoItemRequest request,
        CancellationToken cancellationToken)
    {
        var todoItem = await todoItemService.CreateAsync(request, cancellationToken);
        var viewModel = TodoItemViewModel.FromResult(todoItem);
        return CreatedAtAction(nameof(GetByIdAsync), new { id = viewModel.Id }, viewModel);
    }

    /// <summary>
    /// Updates an existing to-do item.
    /// </summary>
    /// <param name="id">The to-do identifier.</param>
    /// <param name="request">The update request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated item.</returns>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(TodoItemViewModel), StatusCodes.Status200OK)]
    public async Task<ActionResult<TodoItemViewModel>> UpdateAsync(
        Guid id,
        [FromBody] UpdateTodoItemRequest request,
        CancellationToken cancellationToken)
    {
        var todoItem = await todoItemService.UpdateAsync(id, request, cancellationToken);
        return Ok(TodoItemViewModel.FromResult(todoItem));
    }

    /// <summary>
    /// Toggles the completion state of a to-do item.
    /// </summary>
    /// <param name="id">The to-do identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated item.</returns>
    [HttpPatch("{id:guid}/toggle-complete")]
    [ProducesResponseType(typeof(TodoItemViewModel), StatusCodes.Status200OK)]
    public async Task<ActionResult<TodoItemViewModel>> ToggleCompletionAsync(Guid id, CancellationToken cancellationToken)
    {
        var todoItem = await todoItemService.ToggleCompletionAsync(id, cancellationToken);
        return Ok(TodoItemViewModel.FromResult(todoItem));
    }

    /// <summary>
    /// Archives a to-do item.
    /// </summary>
    /// <param name="id">The to-do identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The archived item.</returns>
    [HttpPatch("{id:guid}/archive")]
    [ProducesResponseType(typeof(TodoItemViewModel), StatusCodes.Status200OK)]
    public async Task<ActionResult<TodoItemViewModel>> ArchiveAsync(Guid id, CancellationToken cancellationToken)
    {
        var todoItem = await todoItemService.ArchiveAsync(id, cancellationToken);
        return Ok(TodoItemViewModel.FromResult(todoItem));
    }

    private static TodoCursor? DecodeCursor(string? cursor)
    {
        if (string.IsNullOrWhiteSpace(cursor))
        {
            return null;
        }

        var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(cursor));
        var parts = decoded.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length != 2)
        {
            return null;
        }

        var ticks = long.Parse(parts[0]);
        var dateTime = new DateTime(ticks, DateTimeKind.Utc);
        return new TodoCursor(new DateTimeOffset(dateTime), Guid.Parse(parts[1]));
    }
}
