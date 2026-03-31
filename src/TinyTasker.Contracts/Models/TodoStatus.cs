namespace TinyTasker.Contracts.Models;

/// <summary>
/// Represents the lifecycle state of a to-do item.
/// </summary>
public enum TodoStatus
{
    /// <summary>
    /// Work not yet started.
    /// </summary>
    Backlog = 1,

    /// <summary>
    /// Work currently in progress.
    /// </summary>
    InProgress = 2,

    /// <summary>
    /// Work completed successfully.
    /// </summary>
    Completed = 3,

    /// <summary>
    /// Work removed from active planning.
    /// </summary>
    Archived = 4
}
