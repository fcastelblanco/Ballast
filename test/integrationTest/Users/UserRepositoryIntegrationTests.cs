using Application.Common.Interfaces;
using Application.Users;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Infrastructure.Services;

namespace integrationTest.Users;

public class UserRepositoryIntegrationTests : IAsyncLifetime
{
    private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"ballast_it_{Guid.NewGuid():N}.db");
    private IDbConnectionFactory _factory = null!;
    private UserRepository _repository = null!;
    private readonly PasswordHasher _hasher = new();

    public async Task InitializeAsync()
    {
        _factory = new SqliteConnectionFactory($"Data Source={_dbPath}");
        _repository = new UserRepository(_factory);
        await new DatabaseInitializer(_factory, _hasher).InitializeAsync();
    }

    public Task DisposeAsync()
    {
        TryDelete(_dbPath);
        TryDelete(_dbPath + "-shm");
        TryDelete(_dbPath + "-wal");
        return Task.CompletedTask;
    }

    [Fact]
    public async Task AddAsync_PersistsUser()
    {
        var user = new User { Email = "a@b.com", PasswordHash = "h", FirstName = "A", LastName = "B" };

        var created = await _repository.AddAsync(user);
        var all = await _repository.GetAllAsync();

        Assert.NotEqual(Guid.Empty, created.Id);
        Assert.Contains(all, u => u.Email == "a@b.com");
    }

    [Fact]
    public async Task GetByEmailAsync_ReturnsMatchingUser()
    {
        await _repository.AddAsync(new User { Email = "find@me.com", PasswordHash = "h", FirstName = "F", LastName = "M" });

        var found = await _repository.GetByEmailAsync("find@me.com");

        Assert.NotNull(found);
        Assert.Equal("find@me.com", found.Email);
    }

    [Fact]
    public async Task GetByEmailAsync_CaseInsensitive_ReturnsUser()
    {
        await _repository.AddAsync(new User { Email = "case@test.com", PasswordHash = "h", FirstName = "C", LastName = "T" });

        var found = await _repository.GetByEmailAsync("CASE@TEST.COM");

        Assert.NotNull(found);
    }

    [Fact]
    public async Task GetByEmailAsync_UnknownEmail_ReturnsNull()
    {
        var result = await _repository.GetByEmailAsync("none@none.com");
        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateAsync_PersistsChanges()
    {
        var user = new User { Email = "u@b.com", PasswordHash = "h", FirstName = "Old", LastName = "Name" };
        await _repository.AddAsync(user);

        user.FirstName = "New";
        user.UpdatedAt = DateTimeOffset.UtcNow;
        await _repository.UpdateAsync(user);

        var reloaded = await _repository.GetByIdAsync(user.Id);
        Assert.Equal("New", reloaded!.FirstName);
        Assert.NotNull(reloaded.UpdatedAt);
    }

    [Fact]
    public async Task DeleteAsync_RemovesUser()
    {
        var user = new User { Email = "del@b.com", PasswordHash = "h", FirstName = "D", LastName = "E" };
        await _repository.AddAsync(user);

        await _repository.DeleteAsync(user);

        var found = await _repository.GetByIdAsync(user.Id);
        Assert.Null(found);
    }

    [Fact]
    public async Task RegisterThenLogin_FullPipeline()
    {
        var jwtService = new FakeJwtService();
        var sut = new UserService(_repository, _hasher, jwtService);

        await sut.RegisterAsync("full@pipeline.com", "secret", "Full", "Pipeline");
        var loginResult = await sut.LoginAsync("full@pipeline.com", "secret");

        Assert.Equal("fake-token", loginResult.Token);
        Assert.Equal("full@pipeline.com", loginResult.User.Email);
    }

    private static void TryDelete(string path)
    {
        try { File.Delete(path); } catch { }
    }
}

file sealed class FakeJwtService : IJwtService
{
    public (string Token, DateTimeOffset ExpiresAt) GenerateToken(User user)
        => ("fake-token", DateTimeOffset.UtcNow.AddHours(1));
}
