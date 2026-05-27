using Microsoft.EntityFrameworkCore;
using MovieSearch.Data;
using MovieSearch.Data.Entities;
using MovieSearch.Shared.Features.SearchHistory;

namespace MovieSearch.Features.SearchHistory.Record;

public sealed class RecordSearchQueryHandler(MovieSearchDbContext dbContext)
{
    public async Task HandleAsync(RecordSearchQueryRequest request, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Query);

        var query = request.Query.Trim();
        var normalizedQuery = query.ToUpperInvariant();

        var existing = await dbContext.SearchQueries
            .FirstOrDefaultAsync(x => x.NormalizedQuery == normalizedQuery, cancellationToken);

        if (existing is null)
        {
            dbContext.SearchQueries.Add(new SearchQueryEntity
            {
                Query = query,
                NormalizedQuery = normalizedQuery,
                LastSearchedAtUtc = DateTime.UtcNow
            });
        }
        else
        {
            existing.Query = query;
            existing.LastSearchedAtUtc = DateTime.UtcNow;
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        var obsoleteEntries = await dbContext.SearchQueries
            .OrderByDescending(x => x.LastSearchedAtUtc)
            .ThenByDescending(x => x.Id)
            .Skip(5)
            .ToArrayAsync(cancellationToken);

        if (obsoleteEntries.Length > 0)
        {
            dbContext.SearchQueries.RemoveRange(obsoleteEntries);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
