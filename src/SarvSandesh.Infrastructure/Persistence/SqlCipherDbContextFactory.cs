using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace SarvSandesh.Infrastructure.Persistence;

public static class SqlCipherDbContextFactory
{
    public static SarvSandeshDbContext Create(string databasePath, string key)
    {
        SQLitePCL.Batteries_V2.Init();

        var connection = new SqliteConnection($"Data Source={databasePath};Mode=ReadWriteCreate");
        connection.Open();

        using (var pragma = connection.CreateCommand())
        {
            pragma.CommandText = "PRAGMA key = $key;";
            pragma.Parameters.AddWithValue("$key", key);
            pragma.ExecuteNonQuery();
        }

        var options = new DbContextOptionsBuilder<SarvSandeshDbContext>()
            .UseSqlite(connection)
            .Options;

        return new SarvSandeshDbContext(options);
    }
}
