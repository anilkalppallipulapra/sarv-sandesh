using Microsoft.EntityFrameworkCore;

namespace SarvSandesh.Infrastructure.Persistence;

public static class UniversalSearchMigration
{
    public static async ValueTask EnsureFts5Async(SarvSandeshDbContext dbContext, CancellationToken cancellationToken = default)
    {
        const string createTableSql = """
            CREATE VIRTUAL TABLE IF NOT EXISTS universal_search
            USING fts5(entity_type, entity_id UNINDEXED, title, body, metadata);
            """;

        await dbContext.Database.ExecuteSqlRawAsync(createTableSql, cancellationToken);
    }
}
