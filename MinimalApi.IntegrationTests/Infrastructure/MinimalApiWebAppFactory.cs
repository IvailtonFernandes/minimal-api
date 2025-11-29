using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MinimalApi.Infrastructure.Db;
using Testcontainers.MySql;

namespace MinimalApi.IntegrationTests.Infrastructure;

public class MinimalApiWebAppFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MySqlContainer _mySqlContainer = new MySqlBuilder()
        .WithImage("mysql:8.0.33")
        .WithDatabase("minimalapi")
        .WithUsername("root")
        .WithPassword("root")
        .Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:DefaultConnection", _mySqlContainer.GetConnectionString());
    }

    public async Task InitializeAsync()
    {
        await _mySqlContainer.StartAsync();

        using IServiceScope scope = Services.CreateScope();
        MinimalApiContext context = scope.ServiceProvider.GetRequiredService<MinimalApiContext>();
        if (context.Database.GetPendingMigrations().Any())
        {
            context.Database.Migrate();
        }
    }

    public new async Task DisposeAsync()
    {
        await _mySqlContainer.StopAsync();
    }
}