using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using MovieSearch.Data;
using MovieSearch.Features.SearchHistory.Record;
using MovieSearch.Shared.Features.SearchHistory;

namespace MovieSearch.Tests.Features.SearchHistory.Record;

public sealed class RecordSearchQueryHandlerTests
{
    [Fact]
    public async Task HandleAsync_should_keep_latest_five_unique_queries()
    {
        await using var dbContext = CreateDbContext();
        var handler = new RecordSearchQueryHandler(dbContext);

        await handler.HandleAsync(new RecordSearchQueryRequest("matrix"), CancellationToken.None);
        await handler.HandleAsync(new RecordSearchQueryRequest("alien"), CancellationToken.None);
        await handler.HandleAsync(new RecordSearchQueryRequest("inception"), CancellationToken.None);
        await handler.HandleAsync(new RecordSearchQueryRequest("interstellar"), CancellationToken.None);
        await handler.HandleAsync(new RecordSearchQueryRequest("arrival"), CancellationToken.None);
        await handler.HandleAsync(new RecordSearchQueryRequest("MATRIX"), CancellationToken.None);
        await handler.HandleAsync(new RecordSearchQueryRequest("dune"), CancellationToken.None);

        var values = await dbContext.SearchQueries
            .OrderByDescending(x => x.LastSearchedAtUtc)
            .Select(x => x.Query)
            .ToListAsync();

        values.Should().HaveCount(5);
        values.Should().ContainInOrder("dune", "MATRIX", "arrival", "interstellar", "inception");
    }

    private static MovieSearchDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<MovieSearchDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new MovieSearchDbContext(options);
    }
}
