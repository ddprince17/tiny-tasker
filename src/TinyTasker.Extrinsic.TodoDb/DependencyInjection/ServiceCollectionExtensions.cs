using TinyTasker.Extrinsic.TodoDb.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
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
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddTodoDbExtrinsic(this IServiceCollection services)
    {
        services.AddDbContext<TodoDbContext>(options => options.UseInMemoryDatabase("todo-management"));
        services.AddScoped<ITodoItemRepository, TodoItemRepository>();
        services.AddScoped<TodoDatabaseSeeder>();

        return services;
    }
}