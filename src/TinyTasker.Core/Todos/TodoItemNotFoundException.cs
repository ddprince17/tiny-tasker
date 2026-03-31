namespace TinyTasker.Core.Todos;

/// <summary>
/// Thrown when a requested to-do item does not exist.
/// </summary>
public sealed class TodoItemNotFoundException(Guid id) : Exception($"Todo item '{id}' was not found.")
{
}
