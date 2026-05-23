using Application.Common.Interfaces;
using Domain.Entities;

namespace Infrastructure.Data;

public class DatabaseInitializer(IDbConnectionFactory factory, IPasswordHasher passwordHasher)
{
    public async Task InitializeAsync()
    {
        using var conn = factory.Create();
        await conn.OpenAsync();
        using var cmd = conn.CreateCommand();

        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS Users (
                Id          TEXT NOT NULL PRIMARY KEY,
                Email       TEXT NOT NULL UNIQUE COLLATE NOCASE,
                PasswordHash TEXT NOT NULL,
                FirstName   TEXT NOT NULL,
                LastName    TEXT NOT NULL,
                CreatedAt   TEXT NOT NULL,
                UpdatedAt   TEXT
            );
            """;
        await cmd.ExecuteNonQueryAsync();

        await SeedAsync(conn);
    }

    private async Task SeedAsync(Microsoft.Data.Sqlite.SqliteConnection conn)
    {
        using var countCmd = conn.CreateCommand();
        countCmd.CommandText = "SELECT COUNT(*) FROM Users";
        var count = (long)(await countCmd.ExecuteScalarAsync())!;
        if (count > 0) return;

        var seeds = new[]
        {
            new User { Email = "admin@ballast.dev", PasswordHash = passwordHasher.Hash("Admin1234!"), FirstName = "Admin", LastName = "User" },
            new User { Email = "alice@ballast.dev", PasswordHash = passwordHasher.Hash("Alice1234!"), FirstName = "Alice", LastName = "Smith" },
            new User { Email = "bob@ballast.dev",   PasswordHash = passwordHasher.Hash("Bob12345!"),  FirstName = "Bob",   LastName = "Jones" },
        };

        foreach (var user in seeds)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = """
                INSERT INTO Users (Id, Email, PasswordHash, FirstName, LastName, CreatedAt)
                VALUES (@id, @email, @hash, @firstName, @lastName, @createdAt)
                """;
            cmd.Parameters.AddWithValue("@id", user.Id.ToString());
            cmd.Parameters.AddWithValue("@email", user.Email);
            cmd.Parameters.AddWithValue("@hash", user.PasswordHash);
            cmd.Parameters.AddWithValue("@firstName", user.FirstName);
            cmd.Parameters.AddWithValue("@lastName", user.LastName);
            cmd.Parameters.AddWithValue("@createdAt", user.CreatedAt.ToString("O"));
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
