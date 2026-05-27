using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using MovieSearch.Data;
using MovieSearch.Features.Movies.Details;
using MovieSearch.Features.Movies.Search;
using MovieSearch.Features.SearchHistory.Record;
using MovieSearch.Infrastructure.ClientAdapters;
using MovieSearch.Infrastructure.Omdb;

namespace MovieSearch.Tests.Infrastructure.ClientAdapters;

public sealed class ServerMoviesApiClientTests
{
    [Fact]
    public async Task SearchAsync_should_return_search_results_and_record_history()
    {
        await using var dbContext = CreateDbContext();
        var omdbClient = new Mock<IOmdbClient>();
        omdbClient
            .Setup(x => x.SearchByTitleAsync("matrix", It.IsAny<CancellationToken>()))
            .ReturnsAsync([
                new OmdbMovieSearchItem("tt0133093", "The Matrix", "1999", "movie", "poster")
            ]);

        var adapter = CreateApiClient(omdbClient.Object, dbContext);
        var result = await adapter.SearchAsync("matrix", CancellationToken.None);

        result.Should().ContainSingle();
        result[0].ImdbId.Should().Be("tt0133093");
        dbContext.SearchQueries.Should().ContainSingle(x => x.Query == "matrix");
    }

    [Fact]
    public async Task GetDetailsAsync_should_delegate_to_details_handler()
    {
        await using var dbContext = CreateDbContext();
        var omdbClient = new Mock<IOmdbClient>();
        omdbClient
            .Setup(x => x.GetByImdbIdAsync("tt0133093", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new OmdbMovieDetails(
                "tt0133093",
                "The Matrix",
                "1999",
                "R",
                "136 min",
                "Action",
                "The Wachowskis",
                "A hacker learns about reality.",
                "English",
                "USA",
                "8.7",
                "poster"));

        var adapter = CreateApiClient(omdbClient.Object, dbContext);
        var result = await adapter.GetDetailsAsync("tt0133093", CancellationToken.None);

        result.Should().NotBeNull();
        result!.Title.Should().Be("The Matrix");
        result.ImdbRating.Should().Be("8.7");
    }

    private static ServerMoviesApiClient CreateApiClient(IOmdbClient omdbClient, MovieSearchDbContext dbContext)
    {
        var searchHandler = new SearchMoviesHandler(omdbClient);
        var recordSearchQueryHandler = new RecordSearchQueryHandler(dbContext);
        var searchMoviesWithHistoryHandler = new SearchMoviesWithHistoryHandler(searchHandler, recordSearchQueryHandler);
        var detailsHandler = new GetMovieDetailsHandler(omdbClient);
        return new ServerMoviesApiClient(searchMoviesWithHistoryHandler, detailsHandler);
    }

    private static MovieSearchDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<MovieSearchDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new MovieSearchDbContext(options);
    }
}
