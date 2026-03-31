using AutoFixture;
using AutoFixture.AutoFakeItEasy;
using FakeItEasy;
using FluentAssertions;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TinyTasker.Contracts.Configuration;
using TinyTasker.Contracts.Models;
using TinyTasker.Core.Todos;
using TinyTasker.Extrinsic.TodoDb.Contracts;

namespace TinyTasker.Core.Tests;

/// <summary>
/// Covers the primary to-do service use cases.
/// </summary>
[TestClass]
public sealed class TodoItemServiceTests
{
    /// <summary>
    /// Verifies that creating an item uses the default backlog workflow state.
    /// </summary>
    [TestMethod]
    public async Task CreateAsync_ShouldCreateBacklogItem()
    {
        var fixture = CreateFixture();
        var repository = fixture.Freeze<ITodoItemRepository>();
        TodoItem? persistedItem = null;

        A.CallTo(() => repository.AddAsync(A<TodoItem>._, A<CancellationToken>._))
            .Invokes(call => persistedItem = call.GetArgument<TodoItem>(0))
            .Returns(Task.CompletedTask);
        A.CallTo(() => repository.SaveChangesAsync(A<CancellationToken>._))
            .Returns(Task.CompletedTask);

        var service = fixture.Create<TodoItemService>();

        var result = await service.CreateAsync(
            new CreateTodoItemRequest
            {
                Title = "Write tests",
                Description = "Cover the happy path.",
                Priority = TodoPriority.High
            },
            CancellationToken.None);

        result.Title.Should().Be("Write tests");
        result.Status.Should().Be(TodoStatus.Backlog);
        result.Priority.Should().Be(TodoPriority.High);
        persistedItem.Should().NotBeNull();
        persistedItem!.Status.Should().Be(TodoStatus.Backlog);
        A.CallTo(() => repository.SaveChangesAsync(A<CancellationToken>._)).MustHaveHappenedOnceExactly();
    }

    /// <summary>
    /// Verifies that toggling completion moves between completed and backlog states.
    /// </summary>
    [TestMethod]
    public async Task ToggleCompletionAsync_ShouldCompleteThenReopenItem()
    {
        var fixture = CreateFixture();
        var repository = fixture.Freeze<ITodoItemRepository>();
        var now = FixedUtcNow;
        var todoItem = new TodoItem
        {
            Id = Guid.NewGuid(),
            Title = "Ship MVP",
            Priority = TodoPriority.Medium,
            Status = TodoStatus.Backlog,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
            CompletedAtUtc = null
        };

        A.CallTo(() => repository.GetByIdAsync(todoItem.Id, A<CancellationToken>._))
            .Returns(todoItem);
        A.CallTo(() => repository.SaveChangesAsync(A<CancellationToken>._))
            .Returns(Task.CompletedTask);

        var service = fixture.Create<TodoItemService>();

        var completed = await service.ToggleCompletionAsync(todoItem.Id, CancellationToken.None);
        var reopened = await service.ToggleCompletionAsync(todoItem.Id, CancellationToken.None);

        completed.Status.Should().Be(TodoStatus.Completed);
        reopened.Status.Should().Be(TodoStatus.Backlog);
        reopened.CompletedAtUtc.Should().BeNull();
        A.CallTo(() => repository.SaveChangesAsync(A<CancellationToken>._)).MustHaveHappenedTwiceExactly();
    }

    /// <summary>
    /// Verifies that overdue items are reflected in the dashboard summary.
    /// </summary>
    [TestMethod]
    public async Task GetListPageAsync_ShouldCalculateOverdueSummary()
    {
        var fixture = CreateFixture();
        var repository = fixture.Freeze<ITodoItemRepository>();
        TodoQuery? capturedQuery = null;
        var overdueItem = new TodoItem
        {
            Id = Guid.NewGuid(),
            Title = "Past due item",
            Priority = TodoPriority.Medium,
            Status = TodoStatus.Backlog,
            DueDate = new DateOnly(2026, 3, 29),
            CreatedAtUtc = FixedUtcNow,
            UpdatedAtUtc = FixedUtcNow,
            CompletedAtUtc = null
        };

        A.CallTo(() => repository.GetPageAsync(A<TodoQuery>._, A<CancellationToken>._))
            .Invokes(call => capturedQuery = call.GetArgument<TodoQuery>(0))
            .Returns(new TodoPageResult(
                [overdueItem],
                new TodoSummaryResult(Total: 1, Backlog: 1, InProgress: 0, Completed: 0, Overdue: 1),
                null));

        var service = fixture.Create<TodoItemService>();

        var dashboard = await service.GetListPageAsync(new TodoQuery { PageSize = 200 }, CancellationToken.None);

        dashboard.Summary.Total.Should().Be(1);
        dashboard.Summary.Overdue.Should().Be(1);
        dashboard.Items.Single().IsOverdue.Should().BeTrue();
        capturedQuery.Should().NotBeNull();
        capturedQuery!.PageSize.Should().Be(50);
        capturedQuery.CurrentDate.Should().Be(new DateOnly(2026, 3, 30));
    }

    /// <summary>
    /// Verifies that the configured time zone can also be provided as an IANA identifier.
    /// </summary>
    [TestMethod]
    public async Task GetListPageAsync_ShouldSupportIanaTimeZoneIdentifier()
    {
        var fixture = CreateFixture("America/New_York");
        var repository = fixture.Freeze<ITodoItemRepository>();
        TodoQuery? capturedQuery = null;

        A.CallTo(() => repository.GetPageAsync(A<TodoQuery>._, A<CancellationToken>._))
            .Invokes(call => capturedQuery = call.GetArgument<TodoQuery>(0))
            .Returns(new TodoPageResult(
                [],
                new TodoSummaryResult(Total: 0, Backlog: 0, InProgress: 0, Completed: 0, Overdue: 0),
                null));

        var service = fixture.Create<TodoItemService>();

        var dashboard = await service.GetListPageAsync(new TodoQuery(), CancellationToken.None);

        dashboard.Summary.Overdue.Should().Be(0);
        capturedQuery.Should().NotBeNull();
        capturedQuery!.CurrentDate.Should().Be(new DateOnly(2026, 3, 30));
    }

    private static readonly DateTimeOffset FixedUtcNow = new(2026, 3, 30, 12, 0, 0, TimeSpan.Zero);

    private static Fixture CreateFixture(
        string timeZoneId = "Eastern Standard Time")
    {
        var fixture = new Fixture();
        fixture.Customize(new AutoFakeItEasyCustomization());

        fixture.Register<TimeProvider>(() => new TestTimeProvider(FixedUtcNow));

        var optionsMonitor = fixture.Freeze<IOptionsMonitor<TimeZoneOptions>>();
        var options = new TimeZoneOptions
        {
            Id = timeZoneId
        };

        A.CallTo(() => optionsMonitor.CurrentValue).Returns(options);
        A.CallTo(() => optionsMonitor.Get(A<string?>._)).Returns(options);

        return fixture;
    }
}
