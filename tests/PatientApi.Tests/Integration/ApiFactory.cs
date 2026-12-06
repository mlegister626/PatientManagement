using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PatientApi.Data;
using Testcontainers.MySql;

namespace PatientApi.Tests.Integration;

public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    // A throwaway MySQL server. Same major version as yours (check with: SELECT VERSION();)
    private readonly MySqlContainer _db = new MySqlBuilder("mysql:9.3")
        .WithDatabase("patients_test")
        .WithUsername("test")
        .WithPassword("test")
        .Build();

    // xUnit calls this once before any test in the collection runs
    public async Task InitializeAsync()
    {
        await _db.StartAsync();

        // Your Program.cs reads these env vars, so point them at the container.
        // Must happen BEFORE the API starts (it starts on first use of Services/CreateClient).
        Environment.SetEnvironmentVariable("DB_HOST", _db.Hostname);
        Environment.SetEnvironmentVariable("DB_PORT", _db.GetMappedPublicPort(3306).ToString());
        Environment.SetEnvironmentVariable("DB_NAME", "patients_test");
        Environment.SetEnvironmentVariable("DB_USER", "test");
        Environment.SetEnvironmentVariable("DB_PASSWORD", "test");

        // Build the tables from your real Migrations folder
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await context.Database.MigrateAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
    }

    // Named this way because WebApplicationFactory already has its own DisposeAsync
    async Task IAsyncLifetime.DisposeAsync()
    {
        await _db.DisposeAsync();   // stops and deletes the container
        await base.DisposeAsync();
    }
}