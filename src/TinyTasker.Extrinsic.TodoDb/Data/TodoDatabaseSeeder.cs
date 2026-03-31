using Microsoft.EntityFrameworkCore;
using TinyTasker.Contracts.Models;

namespace TinyTasker.Extrinsic.TodoDb.Data;

/// <summary>
/// Seeds the in-memory database with starter data.
/// </summary>
public sealed class TodoDatabaseSeeder(TodoDbContext dbContext)
{
    /// <summary>
    /// Seeds the database when it is empty.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        if (await dbContext.TodoItems.AnyAsync(cancellationToken))
        {
            return;
        }

        var now = DateTimeOffset.UtcNow;
        var items = new[]
        {
            CreateSeedItem("Shape API contract", "Define endpoints, validation, and problem details.", TodoPriority.High, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)), now.AddHours(-8)),
            CreateSeedItem("Build Vue dashboard", "Create a responsive board with quick actions and filtering.", TodoPriority.Critical, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(2)), now.AddHours(-6)),
            CreateSeedItem("Document trade-offs", "Capture assumptions, scalability notes, and future work.", TodoPriority.Medium, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(4)), now.AddHours(-2))
        };

        items[1].Status = TodoStatus.InProgress;
        items[1].UpdatedAtUtc = now.AddHours(-4);
        items[2].Status = TodoStatus.Completed;
        items[2].CompletedAtUtc = now.AddHours(-1);
        items[2].UpdatedAtUtc = now.AddHours(-1);

        await dbContext.TodoItems.AddRangeAsync(items, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static TodoItem CreateSeedItem(
        string title,
        string? description,
        TodoPriority priority,
        DateOnly? dueDate,
        DateTimeOffset createdAtUtc)
    {
        return new TodoItem
        {
            Id = Guid.NewGuid(),
            Title = title,
            Description = description,
            Priority = priority,
            DueDate = dueDate,
            Status = TodoStatus.Backlog,
            CreatedAtUtc = createdAtUtc,
            UpdatedAtUtc = createdAtUtc
        };
    }
}
