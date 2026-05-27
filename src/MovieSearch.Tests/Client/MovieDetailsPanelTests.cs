using Bunit;
using FluentAssertions;
using MudBlazor;
using MudBlazor.Services;
using MovieSearch.Client.Components.Home;
using MovieSearch.Shared.Features.Movies;

namespace MovieSearch.Tests.Client;

public sealed class MovieDetailsPanelTests : TestContext
{
    [Fact]
    public void Loading_state_should_render_stable_placeholder_layout()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddMudServices();

        var cut = RenderComponent<MovieDetailsPanel>(parameters => parameters
            .Add(x => x.IsLoadingDetails, true)
            .Add(x => x.SelectedMovie, (MovieDetails?)null));

        cut.Find(".movie-details-panel");
        cut.Find(".movie-details-layout--loading");
        cut.Find(".movie-details-content-grid");
        cut.FindComponent<MudProgressCircular>();
        cut.FindComponents<MudSkeleton>().Count.Should().BeGreaterThan(0);
        cut.Markup.Should().Contain("Loading movie details...");
    }

    [Fact]
    public void Loaded_state_should_render_movie_details_content()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddMudServices();

        var cut = RenderComponent<MovieDetailsPanel>(parameters => parameters
            .Add(x => x.IsLoadingDetails, false)
            .Add(x => x.SelectedMovie, CreateMatrixDetails()));

        cut.Find(".movie-details-panel");
        cut.Find(".movie-details-content-grid");
        cut.Markup.Should().Contain("The Matrix (1999)");
        cut.Markup.Should().Contain("IMDb Rating:");
        cut.Markup.Should().Contain("Genre:");
        cut.Markup.Should().Contain("Runtime:");
        cut.Markup.Should().Contain("Director:");

        var boldLabels = cut.FindAll("strong");
        boldLabels.Should().HaveCount(5);
        boldLabels[0].TextContent.Should().Be("IMDb Rating:");
        boldLabels[1].TextContent.Should().Be("Genre:");
        boldLabels[2].TextContent.Should().Be("Runtime:");
        boldLabels[3].TextContent.Should().Be("Director:");
        boldLabels[4].TextContent.Should().Be("Link:");

        var imdbLink = cut.Find("a[href='https://www.imdb.com/title/tt0133093/']");
        imdbLink.TextContent.Should().Contain("View on IMDb");
        imdbLink.QuerySelector("svg").Should().NotBeNull();
        imdbLink.GetAttribute("target").Should().Be("_blank");
        imdbLink.GetAttribute("rel").Should().Be("noopener noreferrer");

        cut.Markup.Should().Contain("Neo discovers the truth.");
        cut.FindAll("img").Single().GetAttribute("alt").Should().Be("Poster for The Matrix");
    }

    [Fact]
    public void Empty_state_should_render_no_markup()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddMudServices();

        var cut = RenderComponent<MovieDetailsPanel>(parameters => parameters
            .Add(x => x.IsLoadingDetails, false)
            .Add(x => x.SelectedMovie, (MovieDetails?)null));

        cut.Markup.Trim().Should().BeEmpty();
    }

    private static MovieDetails CreateMatrixDetails()
    {
        return new MovieDetails(
            "tt0133093",
            "The Matrix",
            "1999",
            "R",
            "136 min",
            "Action, Sci-Fi",
            "Lana Wachowski, Lilly Wachowski",
            "Neo discovers the truth.",
            "English",
            "USA",
            "8.7",
            "poster");
    }
}
