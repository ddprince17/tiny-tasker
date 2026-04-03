using TinyTasker.Extrinsic.TodoDb.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TinyTasker.Extrinsic.TodoDb.Data;

// ReSharper disable CheckNamespace

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Registers the todo database extrinsic and its concrete dependencies.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds the todo database extrinsic services.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddTodoDbExtrinsic(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("TodoDb")
            ?? "Data Source=tinytasker.db";

        services.AddDbContext<TodoDbContext>(options => options.UseSqlite(connectionString));
        services.AddScoped<ITodoItemRepository, TodoItemRepository>();
        services.AddScoped<TodoDatabaseSeeder>();

        return services;
    }
}
