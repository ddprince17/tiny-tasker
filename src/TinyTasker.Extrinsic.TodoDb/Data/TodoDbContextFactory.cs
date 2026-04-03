using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TinyTasker.Extrinsic.TodoDb.Data;

/// <summary>
/// Creates the todo database context for EF Core design-time tooling.
/// </summary>
public sealed class TodoDbContextFactory : IDesignTimeDbContextFactory<TodoDbContext>
{
    /// <inheritdoc />
    public TodoDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<TodoDbContext>();
        optionsBuilder.UseSqlite("Data Source=tinytasker.db");

        return new TodoDbContext(optionsBuilder.Options);
    }
}
