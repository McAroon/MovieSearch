using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using MovieSearch.Data;
using MovieSearch.Data.Entities;
using MovieSearch.Infrastructure.ClientAdapters;
using MovieSearch.Features.SearchHistory.GetRecent;

namespace MovieSearch.Tests.Infrastructure.ClientAdapters;

public sealed class ServerSearchHistoryApiClientTests
{
    [Fact]
    public async Task GetRecentAsync_should_delegate_to_handler()
    {
        await using var dbContext = CreateDbContext();
        dbContext.SearchQueries.AddRange(
            new SearchQueryEntity { Query = "matrix", NormalizedQuery = "MATRIX", LastSearchedAtUtc = DateTime.UtcNow.AddMinutes(-2) },
            new SearchQueryEntity { Query = "dune", NormalizedQuery = "DUNE", LastSearchedAtUtc = DateTime.UtcNow.AddMinutes(-1) });
        await dbContext.SaveChangesAsync();

        var recentHandler = new GetRecentSearchesHandler(dbContext);
        var adapter = new ServerSearchHistoryApiClient(recentHandler);

        var result = await adapter.GetRecentAsync(CancellationToken.None);

        result.Should().ContainInOrder("dune", "matrix");
    }

    private static MovieSearchDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<MovieSearchDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new MovieSearchDbContext(options);
    }
}
