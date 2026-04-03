using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TinyTasker.Contracts.Models;

namespace TinyTasker.Extrinsic.TodoDb.Data;

/// <summary>
/// Represents the EF Core database context for the todo database extrinsic.
/// </summary>
public sealed class TodoDbContext(DbContextOptions<TodoDbContext> options) : DbContext(options)
{
    private static readonly Func<DateTimeOffset, long> ConvertDateTimeOffsetToBinary =
        new DateTimeOffsetToBinaryConverter().ConvertToProviderExpression.Compile();

    private static readonly Func<long, DateTimeOffset> ConvertBinaryToDateTimeOffset =
        new DateTimeOffsetToBinaryConverter().ConvertFromProviderExpression.Compile();

    private static readonly ValueConverter<DateTimeOffset?, long?> NullableDateTimeOffsetToBinaryConverter =
        new(
            value => value.HasValue ? ConvertDateTimeOffsetToBinary(value.Value) : null,
            value => value.HasValue ? ConvertBinaryToDateTimeOffset(value.Value) : null);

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

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                if (property.ClrType == typeof(DateTimeOffset))
                {
                    property.SetValueConverter(new DateTimeOffsetToBinaryConverter());
                }
                else if (property.ClrType == typeof(DateTimeOffset?))
                {
                    property.SetValueConverter(NullableDateTimeOffsetToBinaryConverter);
                }
            }
        }
    }
}
