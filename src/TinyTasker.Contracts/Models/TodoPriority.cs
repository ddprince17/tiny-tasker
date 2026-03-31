namespace TinyTasker.Contracts.Models;

/// <summary>
/// Represents the urgency level of a to-do item.
/// </summary>
public enum TodoPriority
{
    /// <summary>
    /// Nice-to-have work.
    /// </summary>
    Low = 1,

    /// <summary>
    /// Standard delivery work.
    /// </summary>
    Medium = 2,

    /// <summary>
    /// Important work with notable urgency.
    /// </summary>
    High = 3,

    /// <summary>
    /// Urgent work with immediate attention required.
    /// </summary>
    Critical = 4
}
