using TinyTasker.Extrinsic.TodoDb.Contracts;
using Microsoft.EntityFrameworkCore;
using TinyTasker.Contracts.Models;

namespace TinyTasker.Extrinsic.TodoDb.Data;

/// <summary>
/// Persists to-do items with EF Core.
/// </summary>
public sealed class TodoItemRepository(TodoDbContext dbContext) : ITodoItemRepository
{
    /// <inheritdoc />
    public async Task<TodoPageResult> GetPageAsync(TodoQuery query, CancellationToken cancellationToken)
    {
        var todoItems = BuildFilteredQuery(query);
        var currentDate = query.CurrentDate ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var items = await todoItems
            .OrderByDescending(todoItem => todoItem.UpdatedAtUtc)
            .ThenByDescending(todoItem => todoItem.Id)
            .ToListAsync(cancellationToken);

        if (query.Cursor is not null)
        {
            items = items
                .Where(todoItem =>
                    todoItem.UpdatedAtUtc < query.Cursor.UpdatedAtUtc
                    || (todoItem.UpdatedAtUtc == query.Cursor.UpdatedAtUtc && todoItem.Id.CompareTo(query.Cursor.Id) < 0))
                .ToList();
        }

        var summary = new TodoSummaryResult(
            items.Count,
            items.Count(todoItem => todoItem.Status == TodoStatus.Backlog),
            items.Count(todoItem => todoItem.Status == TodoStatus.InProgress),
            items.Count(todoItem => todoItem.Status == TodoStatus.Completed),
            items.Count(todoItem =>
                todoItem.Status != TodoStatus.Completed
                && todoItem.Status != TodoStatus.Archived
                && todoItem.DueDate.HasValue
                && todoItem.DueDate.Value < currentDate));

        items = items
            .Take(query.PageSize + 1)
            .ToList();

        var hasMore = items.Count > query.PageSize;
        if (hasMore)
        {
            items.RemoveAt(items.Count - 1);
        }

        TodoCursor? nextCursor = null;
        if (hasMore && items.Count > 0)
        {
            var lastItem = items[^1];
            nextCursor = new TodoCursor(lastItem.UpdatedAtUtc, lastItem.Id);
        }

        return new TodoPageResult(items, summary, nextCursor);
    }

    private IQueryable<TodoItem> BuildFilteredQuery(TodoQuery query)
    {
        var todoItems = dbContext.TodoItems.AsQueryable();

        if (!query.IncludeArchived)
        {
            todoItems = todoItems.Where(todoItem => todoItem.Status != TodoStatus.Archived);
        }

        if (query.Statuses is { Count: > 0 })
        {
            todoItems = todoItems.Where(todoItem => query.Statuses.Contains(todoItem.Status));
        }

        if (query.Priority.HasValue)
        {
            todoItems = todoItems.Where(todoItem => todoItem.Priority == query.Priority.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim().ToLowerInvariant();
            todoItems = todoItems.Where(todoItem =>
                todoItem.Title.ToLower().Contains(search)
                || (todoItem.Description != null && todoItem.Description.ToLower().Contains(search)));
        }

        return todoItems;
    }

    /// <inheritdoc />
    public Task<TodoItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return dbContext.TodoItems.SingleOrDefaultAsync(todoItem => todoItem.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public Task AddAsync(TodoItem todoItem, CancellationToken cancellationToken)
    {
        return dbContext.TodoItems.AddAsync(todoItem, cancellationToken).AsTask();
    }

    /// <inheritdoc />
    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
