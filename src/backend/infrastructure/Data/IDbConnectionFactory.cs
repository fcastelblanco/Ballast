using Microsoft.Data.Sqlite;

namespace Infrastructure.Data;

public interface IDbConnectionFactory
{
    SqliteConnection Create();
}
