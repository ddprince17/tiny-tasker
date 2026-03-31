using Microsoft.Extensions.Options;
using TimeZoneConverter;
using TinyTasker.Contracts;
using TinyTasker.Contracts.Configuration;
using TinyTasker.Contracts.Models;
using TinyTasker.Extrinsic.TodoDb.Contracts;

namespace TinyTasker.Core.Todos;

/// <summary>
/// Implements the to-do item application use cases.
/// </summary>
public sealed class TodoItemService(
    ITodoItemRepository todoItemRepository,
    TimeProvider timeProvider,
    IOptionsMonitor<TimeZoneOptions> timeZoneOptionsMonitor) : ITodoItemService
{
    private const int MaxPageSize = 50;

    /// <inheritdoc />
    public async Task<TodoItemResult> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var todoItem = await GetRequiredItemAsync(id, cancellationToken);
        return Map(todoItem);
    }

    /// <inheritdoc />
    public async Task<TodoListPageResult> GetListPageAsync(TodoQuery query, CancellationToken cancellationToken)
    {
        var normalizedQuery = query with
        {
            PageSize = Math.Clamp(query.PageSize, 1, MaxPageSize),
            CurrentDate = GetCurrentLocalDate()
        };

        var pageResult = await todoItemRepository.GetPageAsync(normalizedQuery, cancellationToken);
        var itemDtos = pageResult.Items.Select(Map).ToList();

        return new TodoListPageResult(
            itemDtos,
            pageResult.Summary,
            EncodeCursor(pageResult.NextCursor));
    }

    /// <inheritdoc />
    public async Task<TodoItemResult> CreateAsync(CreateTodoItemRequest request, CancellationToken cancellationToken)
    {
        ValidateTitle(request.Title);

        var now = timeProvider.GetUtcNow();
        var todoItem = new TodoItem
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            Description = NormalizeDescription(request.Description),
            Priority = request.Priority,
            DueDate = request.DueDate,
            Status = TodoStatus.Backlog,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        await todoItemRepository.AddAsync(todoItem, cancellationToken);
        await todoItemRepository.SaveChangesAsync(cancellationToken);

        return Map(todoItem);
    }

    /// <inheritdoc />
    public async Task<TodoItemResult> UpdateAsync(Guid id, UpdateTodoItemRequest request, CancellationToken cancellationToken)
    {
        var todoItem = await GetRequiredItemAsync(id, cancellationToken);
        EnsureNotArchivedForEdit(todoItem);
        ValidateTitle(request.Title);

        todoItem.Title = request.Title.Trim();
        todoItem.Description = NormalizeDescription(request.Description);
        todoItem.Priority = request.Priority;
        todoItem.DueDate = request.DueDate;
        var now = timeProvider.GetUtcNow();
        todoItem.UpdatedAtUtc = now;

        switch (request.Status)
        {
            case TodoStatus.Backlog:
                Reopen(todoItem, now);
                break;
            case TodoStatus.InProgress:
                Start(todoItem, now);
                break;
            case TodoStatus.Completed:
                Complete(todoItem, now);
                break;
            case TodoStatus.Archived:
                Archive(todoItem, now);
                break;
        }

        await todoItemRepository.SaveChangesAsync(cancellationToken);

        return Map(todoItem);
    }

    /// <inheritdoc />
    public async Task<TodoItemResult> ToggleCompletionAsync(Guid id, CancellationToken cancellationToken)
    {
        var todoItem = await GetRequiredItemAsync(id, cancellationToken);
        var now = timeProvider.GetUtcNow();

        if (todoItem.Status == TodoStatus.Completed)
        {
            Reopen(todoItem, now);
        }
        else
        {
            Complete(todoItem, now);
        }

        await todoItemRepository.SaveChangesAsync(cancellationToken);

        return Map(todoItem);
    }

    /// <inheritdoc />
    public async Task<TodoItemResult> ArchiveAsync(Guid id, CancellationToken cancellationToken)
    {
        var todoItem = await GetRequiredItemAsync(id, cancellationToken);

        Archive(todoItem, timeProvider.GetUtcNow());
        await todoItemRepository.SaveChangesAsync(cancellationToken);

        return Map(todoItem);
    }

    private async Task<TodoItem> GetRequiredItemAsync(Guid id, CancellationToken cancellationToken)
    {
        var todoItem = await todoItemRepository.GetByIdAsync(id, cancellationToken);
        return todoItem ?? throw new TodoItemNotFoundException(id);
    }

    private TodoItemResult Map(TodoItem todoItem)
    {
        var nowDate = GetCurrentLocalDate();
        var isOverdue = todoItem.Status != TodoStatus.Completed
                        && todoItem.Status != TodoStatus.Archived
                        && todoItem.DueDate.HasValue
                        && todoItem.DueDate.Value < nowDate;

        return new TodoItemResult(
            todoItem.Id,
            todoItem.Title,
            todoItem.Description,
            todoItem.DueDate,
            todoItem.Priority,
            todoItem.Status,
            todoItem.CreatedAtUtc,
            todoItem.UpdatedAtUtc,
            todoItem.CompletedAtUtc,
            isOverdue);
    }

    private static string? EncodeCursor(TodoCursor? cursor)
    {
        if (cursor is null)
        {
            return null;
        }

        var rawValue = $"{cursor.UpdatedAtUtc.UtcTicks}|{cursor.Id:D}";
        return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(rawValue));
    }

    private DateOnly GetCurrentLocalDate()
    {
        var localNow = TimeZoneInfo.ConvertTime(timeProvider.GetUtcNow(), GetConfiguredTimeZone());
        return DateOnly.FromDateTime(localNow.DateTime);
    }

    private TimeZoneInfo GetConfiguredTimeZone()
    {
        var configuredId = timeZoneOptionsMonitor.CurrentValue.Id;

        try
        {
            return TZConvert.GetTimeZoneInfo(configuredId);
        }
        catch (TimeZoneNotFoundException exception)
        {
            throw new InvalidOperationException(
                $"The configured time zone '{configuredId}' could not be resolved.",
                exception);
        }
        catch (InvalidTimeZoneException exception)
        {
            throw new InvalidOperationException(
                $"The configured time zone '{configuredId}' is invalid on this host.",
                exception);
        }
    }

    private static void ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("A title is required.", nameof(title));
        }
    }

    private static string? NormalizeDescription(string? description)
    {
        return string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }

    private static void EnsureNotArchivedForEdit(TodoItem todoItem)
    {
        if (todoItem.Status == TodoStatus.Archived)
        {
            throw new InvalidOperationException("Archived items cannot be edited.");
        }
    }

    private static void Start(TodoItem todoItem, DateTimeOffset updatedAtUtc)
    {
        if (todoItem.Status is TodoStatus.Completed or TodoStatus.Archived)
        {
            throw new InvalidOperationException("Only active work items can be started.");
        }

        todoItem.Status = TodoStatus.InProgress;
        todoItem.UpdatedAtUtc = updatedAtUtc;
    }

    private static void Complete(TodoItem todoItem, DateTimeOffset completedAtUtc)
    {
        if (todoItem.Status == TodoStatus.Archived)
        {
            throw new InvalidOperationException("Archived items cannot be completed.");
        }

        todoItem.Status = TodoStatus.Completed;
        todoItem.CompletedAtUtc = completedAtUtc;
        todoItem.UpdatedAtUtc = completedAtUtc;
    }

    private static void Reopen(TodoItem todoItem, DateTimeOffset updatedAtUtc)
    {
        if (todoItem.Status == TodoStatus.Archived)
        {
            throw new InvalidOperationException("Archived items cannot be reopened.");
        }

        todoItem.Status = TodoStatus.Backlog;
        todoItem.CompletedAtUtc = null;
        todoItem.UpdatedAtUtc = updatedAtUtc;
    }

    private static void Archive(TodoItem todoItem, DateTimeOffset updatedAtUtc)
    {
        todoItem.Status = TodoStatus.Archived;
        todoItem.UpdatedAtUtc = updatedAtUtc;
    }
}
