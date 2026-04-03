using Microsoft.EntityFrameworkCore;
using TinyTasker.Contracts.Models;

namespace TinyTasker.Extrinsic.TodoDb.Data;

/// <summary>
/// Seeds the SQLite database with starter data.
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
            CreateSeedItem("Document trade-offs", "Capture assumptions, scalability notes, and future work.", TodoPriority.Medium, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(4)), now.AddHours(-2)),
            CreateSeedItem("Polish onboarding flow", "Review copy and first-run experience for new users.", TodoPriority.Medium, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(6)), now.AddHours(-18)),
            CreateSeedItem("Implement search filters", "Support title, description, and status-based search.", TodoPriority.High, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(3)), now.AddHours(-16)),
            CreateSeedItem("Verify API pagination", "Test cursor behavior with large filtered datasets.", TodoPriority.High, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(5)), now.AddHours(-15)),
            CreateSeedItem("Add release checklist", "Capture deployment and smoke-test steps.", TodoPriority.Low, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10)), now.AddHours(-14)),
            CreateSeedItem("Review accessibility", "Check labels, focus order, and contrast ratios.", TodoPriority.High, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)), now.AddHours(-13)),
            CreateSeedItem("Draft support notes", "Prepare common troubleshooting guidance.", TodoPriority.Low, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(12)), now.AddHours(-12)),
            CreateSeedItem("Tune SQLite indexes", "Assess common filters and ordering paths.", TodoPriority.Medium, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(9)), now.AddHours(-11)),
            CreateSeedItem("Validate archive flow", "Confirm archive behavior in API and UI.", TodoPriority.Medium, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(2)), now.AddHours(-10)),
            CreateSeedItem("Refine loading states", "Make feedback clearer while queries refresh.", TodoPriority.Medium, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)), now.AddHours(-9)),
            CreateSeedItem("Check mobile layout", "Review board composition on smaller screens.", TodoPriority.High, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(8)), now.AddHours(-7)),
            CreateSeedItem("Prepare demo script", "Outline the walkthrough for reviewers.", TodoPriority.Low, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(11)), now.AddHours(-5)),
            CreateSeedItem("Inspect error payloads", "Confirm problem details responses are consistent.", TodoPriority.High, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(3)), now.AddHours(-4)),
            CreateSeedItem("Migrate to SQLite", "Replace in-memory persistence with reproducible storage.", TodoPriority.Critical, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)), now.AddHours(-3)),
            CreateSeedItem("Integrate Vue Query", "Handle caching, invalidation, and loading states.", TodoPriority.Critical, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(2)), now.AddHours(-2.5)),
            CreateSeedItem("Add integration tests", "Cover API behavior through the web host.", TodoPriority.High, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(6)), now.AddHours(-2.25)),
            CreateSeedItem("Triage overdue tasks", "Review items that slipped and update their status.", TodoPriority.Critical, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-2)), now.AddHours(-2)),
            CreateSeedItem("Archive stale notes", "Remove outdated planning items from the active board.", TodoPriority.Low, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-4)), now.AddHours(-1.5)),
            CreateSeedItem("Confirm timezone handling", "Check Eastern time configuration and conversion behavior.", TodoPriority.Medium, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(5)), now.AddHours(-1.25))
        };

        items[1].Status = TodoStatus.InProgress;
        items[1].UpdatedAtUtc = now.AddHours(-4);
        items[2].Status = TodoStatus.Completed;
        items[2].CompletedAtUtc = now.AddHours(-1);
        items[2].UpdatedAtUtc = now.AddHours(-1);
        items[4].Status = TodoStatus.InProgress;
        items[4].UpdatedAtUtc = now.AddHours(-14);
        items[8].Status = TodoStatus.Completed;
        items[8].CompletedAtUtc = now.AddHours(-8);
        items[8].UpdatedAtUtc = now.AddHours(-8);
        items[10].Status = TodoStatus.InProgress;
        items[10].UpdatedAtUtc = now.AddHours(-6);
        items[13].Status = TodoStatus.Completed;
        items[13].CompletedAtUtc = now.AddHours(-3);
        items[13].UpdatedAtUtc = now.AddHours(-3);
        items[14].Status = TodoStatus.InProgress;
        items[14].UpdatedAtUtc = now.AddHours(-2);
        items[16].Status = TodoStatus.Completed;
        items[16].CompletedAtUtc = now.AddHours(-1.75);
        items[16].UpdatedAtUtc = now.AddHours(-1.75);
        items[18].Status = TodoStatus.Archived;
        items[18].UpdatedAtUtc = now.AddHours(-1);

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
