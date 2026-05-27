using Microsoft.EntityFrameworkCore;
using MovieSearch.Data;

namespace MovieSearch.Features.SearchHistory.GetRecent;

public sealed class GetRecentSearchesHandler(MovieSearchDbContext dbContext)
{
    public async Task<IReadOnlyList<string>> HandleAsync(GetRecentSearchesQuery query, CancellationToken cancellationToken)
    {
        return await dbContext.SearchQueries
            .OrderByDescending(x => x.LastSearchedAtUtc)
            .ThenByDescending(x => x.Id)
            .Take(5)
            .Select(x => x.Query)
            .ToArrayAsync(cancellationToken);
    }
}
