using TinyTasker.Contracts.Models;

namespace TinyTasker.Web.ViewModels;

/// <summary>
/// Represents aggregate counts returned by the web API.
/// </summary>
public sealed record TodoSummaryViewModel(
    int Total,
    int Backlog,
    int InProgress,
    int Completed,
    int Overdue)
{
    /// <summary>
    /// Maps a core service result to a web API view model.
    /// </summary>
    public static TodoSummaryViewModel FromResult(TodoSummaryResult result) =>
        new(result.Total, result.Backlog, result.InProgress, result.Completed, result.Overdue);
}
