using Microsoft.EntityFrameworkCore;
using TinyTasker.Contracts.Models;

namespace TinyTasker.Extrinsic.TodoDb.Data;

/// <summary>
/// Represents the EF Core database context for the todo database extrinsic.
/// </summary>
public sealed class TodoDbContext(DbContextOptions<TodoDbContext> options) : DbContext(options)
{
    /// <summary>
    /// Gets the to-do items table.
    /// </summary>
    public DbSet<TodoItem> TodoItems => Set<TodoItem>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TodoItem>(builder =>
        {
            builder.HasKey(todoItem => todoItem.Id);
            builder.Property(todoItem => todoItem.Title).HasMaxLength(100).IsRequired();
            builder.Property(todoItem => todoItem.Description).HasMaxLength(500);
            builder.Property(todoItem => todoItem.Priority).HasConversion<string>().HasMaxLength(16);
            builder.Property(todoItem => todoItem.Status).HasConversion<string>().HasMaxLength(16);
        });
    }
}
