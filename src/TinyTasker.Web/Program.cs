using Microsoft.EntityFrameworkCore;
using TinyTasker.Contracts.Configuration;
using TinyTasker.Extrinsic.TodoDb.Data;
using TinyTasker.Web.ExceptionHandling;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<TimeZoneOptions>(
    builder.Configuration.GetSection(TimeZoneOptions.SectionName));

builder.Services
    .AddProblemDetails()
    .AddExceptionHandler<GlobalExceptionHandler>()
    .AddTodoApplication()
    .AddTodoDbExtrinsic(builder.Configuration)
    .AddCoreServices()
    .AddControllersWithViews();

builder.Services
    .AddOpenApi()
    .AddHealthChecks();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<TodoDbContext>();
    await dbContext.Database.MigrateAsync();

    var seeder = scope.ServiceProvider.GetRequiredService<TodoDatabaseSeeder>();
    await seeder.SeedAsync(CancellationToken.None);
}

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapControllers();
app.MapOpenApi();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/openapi/v1.json", "TinyTasker API v1");
    options.RoutePrefix = "swagger";
});
app.MapHealthChecks("/health");

await app.RunAsync();
