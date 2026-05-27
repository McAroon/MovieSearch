using FluentAssertions;
using Moq;
using MovieSearch.Features.Movies.Search;
using MovieSearch.Infrastructure.Omdb;

namespace MovieSearch.Tests.Features.Movies.Search;

public sealed class SearchMoviesHandlerTests
{
    [Fact]
    public async Task HandleAsync_should_map_omdb_items()
    {
        var omdbClient = new Mock<IOmdbClient>();
        omdbClient
            .Setup(x => x.SearchByTitleAsync("matrix", It.IsAny<CancellationToken>()))
            .ReturnsAsync([
                new OmdbMovieSearchItem("tt0133093", "The Matrix", "1999", "movie", "poster")
            ]);

        var handler = new SearchMoviesHandler(omdbClient.Object);
        var result = await handler.HandleAsync(new SearchMoviesQuery("matrix"), CancellationToken.None);

        result.Should().ContainSingle();
        result[0].ImdbId.Should().Be("tt0133093");
    }
}
