using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TaskFlow.Api.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace TaskFlow.Tests.Infrastructure;

public class TaskFlowWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection =
        new("Data Source=:memory:");

    public TaskFlowWebApplicationFactory()
    {
        _connection.Open();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["Jwt:Key"] =
                        "IntegrationTestSecretKeyMustBeAtLeast32CharactersLong!",
                    ["Jwt:Issuer"] = "TaskFlow.Tests",
                    ["Jwt:Audience"] = "TaskFlow.Tests"
                });
        });

        builder.ConfigureServices(services =>
        {
            // Remove the original DbContext registration.
            services.RemoveAll<TaskFlowDbContext>();
            services.RemoveAll<DbContextOptions<TaskFlowDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<TaskFlowDbContext>>();

            // Register the test database.
            services.AddDbContext<TaskFlowDbContext>(options =>
                options.UseSqlite(_connection));
        });
    }

    public async Task InitializeDatabaseAsync()
    {
        using var scope = Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<TaskFlowDbContext>();

        await db.Database.EnsureCreatedAsync();
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            _connection.Dispose();
        }
    }
}