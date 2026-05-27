using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using MovieSearch.Data;
using MovieSearch.Data.Entities;
using MovieSearch.Features.SearchHistory.GetRecent;

namespace MovieSearch.Tests.Features.SearchHistory.GetRecent;

public sealed class GetRecentSearchesHandlerTests
{
    [Fact]
    public async Task HandleAsync_should_return_most_recent_first()
    {
        await using var dbContext = CreateDbContext();
        dbContext.SearchQueries.AddRange(
            new SearchQueryEntity { Query = "one", NormalizedQuery = "ONE", LastSearchedAtUtc = DateTime.UtcNow.AddMinutes(-3) },
            new SearchQueryEntity { Query = "two", NormalizedQuery = "TWO", LastSearchedAtUtc = DateTime.UtcNow.AddMinutes(-1) },
            new SearchQueryEntity { Query = "three", NormalizedQuery = "THREE", LastSearchedAtUtc = DateTime.UtcNow.AddMinutes(-2) });
        await dbContext.SaveChangesAsync();

        var handler = new GetRecentSearchesHandler(dbContext);
        var result = await handler.HandleAsync(new GetRecentSearchesQuery(), CancellationToken.None);

        result.Should().ContainInOrder("two", "three", "one");
    }

    private static MovieSearchDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<MovieSearchDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new MovieSearchDbContext(options);
    }
}
