using Microsoft.Data.Sqlite;

namespace Infrastructure.Data;

public class SqliteConnectionFactory(string connectionString) : IDbConnectionFactory
{
    public SqliteConnection Create() => new(connectionString);
}
