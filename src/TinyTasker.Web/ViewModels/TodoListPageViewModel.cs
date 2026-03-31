using TinyTasker.Contracts.Models;

namespace TinyTasker.Web.ViewModels;

/// <summary>
/// Represents the paged dataset returned by the web API.
/// </summary>
public sealed record TodoListPageViewModel(
    IReadOnlyList<TodoItemViewModel> Items,
    TodoSummaryViewModel Summary,
    string? NextCursor)
{
    /// <summary>
    /// Maps a core service result to a web API view model.
    /// </summary>
    public static TodoListPageViewModel FromResult(TodoListPageResult result) =>
        new(
            result.Items.Select(TodoItemViewModel.FromResult).ToList(),
            TodoSummaryViewModel.FromResult(result.Summary),
            result.NextCursor);
}
