using Application.Common.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.Data.Sqlite;

namespace Infrastructure.Repositories;

public class UserRepository(IDbConnectionFactory factory) : IUserRepository
{
    private const string SelectColumns =
        "Id, Email, PasswordHash, FirstName, LastName, CreatedAt, UpdatedAt";

    public async Task<IEnumerable<User>> GetAllAsync(CancellationToken ct = default) =>
        await QueryAsync(
            $"SELECT {SelectColumns} FROM Users ORDER BY CreatedAt",
            bind: null, ct);

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await QuerySingleAsync(
            $"SELECT {SelectColumns} FROM Users WHERE Id = @id",
            cmd => cmd.Parameters.AddWithValue("@id", id.ToString()), ct);

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default) =>
        await QuerySingleAsync(
            $"SELECT {SelectColumns} FROM Users WHERE Email = @email COLLATE NOCASE",
            cmd => cmd.Parameters.AddWithValue("@email", email), ct);

    public async Task<User> AddAsync(User user, CancellationToken ct = default)
    {
        await ExecuteAsync("""
            INSERT INTO Users (Id, Email, PasswordHash, FirstName, LastName, CreatedAt)
            VALUES (@id, @email, @hash, @firstName, @lastName, @createdAt)
            """,
            cmd =>
            {
                cmd.Parameters.AddWithValue("@id", user.Id.ToString());
                cmd.Parameters.AddWithValue("@email", user.Email);
                cmd.Parameters.AddWithValue("@hash", user.PasswordHash);
                cmd.Parameters.AddWithValue("@firstName", user.FirstName);
                cmd.Parameters.AddWithValue("@lastName", user.LastName);
                cmd.Parameters.AddWithValue("@createdAt", user.CreatedAt.ToString("O"));
            }, ct);
        return user;
    }

    public async Task<User> UpdateAsync(User user, CancellationToken ct = default)
    {
        await ExecuteAsync("""
            UPDATE Users
            SET Email = @email, FirstName = @firstName, LastName = @lastName, UpdatedAt = @updatedAt
            WHERE Id = @id
            """,
            cmd =>
            {
                cmd.Parameters.AddWithValue("@id", user.Id.ToString());
                cmd.Parameters.AddWithValue("@email", user.Email);
                cmd.Parameters.AddWithValue("@firstName", user.FirstName);
                cmd.Parameters.AddWithValue("@lastName", user.LastName);
                cmd.Parameters.AddWithValue("@updatedAt", user.UpdatedAt?.ToString("O") ?? (object)DBNull.Value);
            }, ct);
        return user;
    }

    public async Task DeleteAsync(User user, CancellationToken ct = default) =>
        await ExecuteAsync(
            "DELETE FROM Users WHERE Id = @id",
            cmd => cmd.Parameters.AddWithValue("@id", user.Id.ToString()), ct);

    #region Private methods

    private async Task<List<User>> QueryAsync(string sql, Action<SqliteCommand>? bind, CancellationToken ct)
    {
        using var conn = await OpenAsync(ct);
        using var cmd = BuildCommand(conn, sql, bind);
        using var reader = await cmd.ExecuteReaderAsync(ct);
        var results = new List<User>();
        while (await reader.ReadAsync(ct))
            results.Add(Map(reader));
        return results;
    }

    private async Task<User?> QuerySingleAsync(string sql, Action<SqliteCommand>? bind, CancellationToken ct)
    {
        using var conn = await OpenAsync(ct);
        using var cmd = BuildCommand(conn, sql, bind);
        using var reader = await cmd.ExecuteReaderAsync(ct);
        return await reader.ReadAsync(ct) ? Map(reader) : null;
    }

    private async Task ExecuteAsync(string sql, Action<SqliteCommand>? bind, CancellationToken ct)
    {
        using var conn = await OpenAsync(ct);
        using var cmd = BuildCommand(conn, sql, bind);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    private async Task<SqliteConnection> OpenAsync(CancellationToken ct)
    {
        var conn = factory.Create();
        await conn.OpenAsync(ct);
        return conn;
    }

    private static SqliteCommand BuildCommand(SqliteConnection conn, string sql, Action<SqliteCommand>? bind)
    {
        var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        bind?.Invoke(cmd);
        return cmd;
    }

    private static User Map(SqliteDataReader r) => new()
    {
        Id = Guid.Parse(r.GetString(0)),
        Email = r.GetString(1),
        PasswordHash = r.GetString(2),
        FirstName = r.GetString(3),
        LastName = r.GetString(4),
        CreatedAt = DateTimeOffset.Parse(r.GetString(5)),
        UpdatedAt = r.IsDBNull(6) ? null : DateTimeOffset.Parse(r.GetString(6)),
    };

    #endregion
}
