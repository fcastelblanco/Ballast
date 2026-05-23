using Application.Common.Interfaces;
using Application.Users;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Json;

namespace endpointTest;

public class App : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly string _dbPath =
        Path.Combine(Path.GetTempPath(), $"ballast_ep_{Guid.NewGuid():N}.db");

    public string AuthToken { get; private set; } = string.Empty;
    public Guid TestUserId { get; private set; }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration(cfg =>
            cfg.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Secret"] = "test-secret-key-that-is-at-least-32-chars-long!!",
                ["Jwt:Issuer"] = "TestBallast",
                ["Jwt:Audience"] = "TestUsers",
                ["Jwt:ExpiryMinutes"] = "60"
            }));

        builder.ConfigureServices(services =>
        {
            // Replace the production IDbConnectionFactory with a test-specific one
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IDbConnectionFactory));
            if (descriptor is not null) services.Remove(descriptor);
            services.AddSingleton<IDbConnectionFactory>(_ => new SqliteConnectionFactory($"Data Source={_dbPath}"));
        });
    }

    public async Task InitializeAsync()
    {
        using var scope = Services.CreateScope();
        var factory = scope.ServiceProvider.GetRequiredService<IDbConnectionFactory>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        await new DatabaseInitializer(factory, hasher).InitializeAsync();

        var client = CreateClient();
        var rsp = await client.PostAsJsonAsync("/auth/register", new
        {
            email = "testuser@ballast.com",
            password = "Test@1234",
            firstName = "Test",
            lastName = "User"
        });

        var auth = await rsp.Content.ReadFromJsonAsync<AuthTokenDto>();
        AuthToken = auth!.Token;
        TestUserId = auth.User.Id;
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        Dispose();
        TryDelete(_dbPath);
        TryDelete(_dbPath + "-shm");
        TryDelete(_dbPath + "-wal");
        await Task.CompletedTask;
    }

    private static void TryDelete(string path)
    {
        try { File.Delete(path); } catch { }
    }
}
