using System.ComponentModel.DataAnnotations;

namespace TinyTasker.Contracts.Models;

/// <summary>
/// Represents the payload required to create a to-do item.
/// </summary>
public sealed class CreateTodoItemRequest
{
    /// <summary>
    /// Gets or sets the title.
    /// </summary>
    [Required]
    [MinLength(3)]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the description.
    /// </summary>
    [MaxLength(500)]
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the due date.
    /// </summary>
    public DateOnly? DueDate { get; set; }

    /// <summary>
    /// Gets or sets the priority.
    /// </summary>
    public TodoPriority Priority { get; set; } = TodoPriority.Medium;
}
