using System.Data.Common;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;

namespace NoteKeeper.Data;

// SQLite when "SqlitePath" is set (Railway), otherwise SQL Server (your PC).
public static class DbConnectionFactory
{
    // The SQL that returns the id of the row just inserted.
    public static string NewIdSql(DbConnection connection)
        => connection is SqliteConnection
            ? "SELECT last_insert_rowid();"
            : "SELECT CAST(SCOPE_IDENTITY() AS INT);";

    public static DbConnection Create(IConfiguration configuration)
    {
        var sqlitePath = configuration["SqlitePath"];

        return string.IsNullOrEmpty(sqlitePath)
            ? new SqlConnection(configuration.GetConnectionString("DefaultConnection"))
            : new SqliteConnection($"Data Source={sqlitePath}");
    }
}
