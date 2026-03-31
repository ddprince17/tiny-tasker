namespace TinyTasker.Contracts.Models;

/// <summary>
/// Represents aggregate counts for the current todo dataset.
/// </summary>
public sealed record TodoSummaryResult(
    int Total,
    int Backlog,
    int InProgress,
    int Completed,
    int Overdue);
