using Bunit;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using MudBlazor.Services;
using MovieSearch.Client.Components.Home;
using MovieSearch.Client.Layout;
using MovieSearch.Client.Pages;
using MovieSearch.Shared.Features.Movies;
using MovieSearch.Shared.Features.SearchHistory;

namespace MovieSearch.Tests.Client;

public sealed class HomePageTests : TestContext
{
    [Fact]
    public void Home_should_render_recent_searches_from_api()
    {
        var moviesApi = new Mock<IMoviesApiClient>();
        var historyApi = new Mock<ISearchHistoryApiClient>();
        historyApi.Setup(x => x.GetRecentAsync(It.IsAny<CancellationToken>())).ReturnsAsync(["matrix", "dune"]);

        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddMudServices();
        Services.AddSingleton(moviesApi.Object);
        Services.AddSingleton(historyApi.Object);

        var cut = RenderHomePage();
        cut.Find("input").Focus();

        cut.WaitForAssertion(() => cut.Markup.Should().Contain("matrix"));
        cut.Markup.Should().Contain("dune");
    }

    [Fact]
    public void Search_should_refresh_recent_searches_without_separate_record_call()
    {
        var moviesApi = new Mock<IMoviesApiClient>();
        moviesApi
            .Setup(x => x.SearchAsync("matrix", It.IsAny<CancellationToken>()))
            .ReturnsAsync([
                new MovieSearchItem("tt0133093", "The Matrix", "1999", "movie", "poster")
            ]);

        var historyApi = new Mock<ISearchHistoryApiClient>();
        historyApi
            .SetupSequence(x => x.GetRecentAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([])
            .ReturnsAsync(["matrix"]);

        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddMudServices();
        Services.AddSingleton(moviesApi.Object);
        Services.AddSingleton(historyApi.Object);

        var cut = RenderHomePage();

        cut.Find("input").Input("matrix");

        cut.WaitForAssertion(() => cut.Markup.Should().Contain("The Matrix"), timeout: TimeSpan.FromSeconds(2));
        historyApi.Verify(x => x.GetRecentAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
        moviesApi.Verify(x => x.SearchAsync("matrix", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public void Selecting_movie_should_open_details_dialog_with_content()
    {
        var moviesApi = new Mock<IMoviesApiClient>();
        moviesApi
            .Setup(x => x.SearchAsync("matrix", It.IsAny<CancellationToken>()))
            .ReturnsAsync([
                new MovieSearchItem("tt0133093", "The Matrix", "1999", "movie", "poster")
            ]);
        moviesApi
            .Setup(x => x.GetDetailsAsync("tt0133093", It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateMatrixDetails());

        var historyApi = new Mock<ISearchHistoryApiClient>();
        historyApi.Setup(x => x.GetRecentAsync(It.IsAny<CancellationToken>())).ReturnsAsync([]);

        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddMudServices();
        Services.AddSingleton(moviesApi.Object);
        Services.AddSingleton(historyApi.Object);

        var cut = RenderHomePage();

        cut.Find("input").Input("matrix");
        cut.WaitForAssertion(() => cut.Markup.Should().Contain("The Matrix (1999)"), timeout: TimeSpan.FromSeconds(2));

        cut.FindAll(".mud-list-item").Single(x => x.TextContent.Contains("The Matrix (1999)")).Click();

        cut.WaitForAssertion(() =>
        {
            var dialog = cut.FindComponent<MovieDetailsDialog>().Instance;
            var detailsPanel = cut.FindComponent<MovieDetailsPanel>().Instance;

            dialog.Visible.Should().BeTrue();
            detailsPanel.SelectedMovie.Should().NotBeNull();
            detailsPanel.SelectedMovie!.ImdbRating.Should().Be("8.7");
            detailsPanel.SelectedMovie.Plot.Should().Be("Neo discovers the truth.");
        }, timeout: TimeSpan.FromSeconds(2));
    }

    [Fact]
    public async Task Close_in_details_dialog_should_hide_movie_details_content()
    {
        var moviesApi = new Mock<IMoviesApiClient>();
        moviesApi
            .Setup(x => x.SearchAsync("matrix", It.IsAny<CancellationToken>()))
            .ReturnsAsync([
                new MovieSearchItem("tt0133093", "The Matrix", "1999", "movie", "poster")
            ]);
        moviesApi
            .Setup(x => x.GetDetailsAsync("tt0133093", It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateMatrixDetails());

        var historyApi = new Mock<ISearchHistoryApiClient>();
        historyApi.Setup(x => x.GetRecentAsync(It.IsAny<CancellationToken>())).ReturnsAsync([]);

        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddMudServices();
        Services.AddSingleton(moviesApi.Object);
        Services.AddSingleton(historyApi.Object);

        var cut = RenderHomePage();

        cut.Find("input").Input("matrix");
        cut.WaitForAssertion(() => cut.Markup.Should().Contain("The Matrix (1999)"), timeout: TimeSpan.FromSeconds(2));

        cut.FindAll(".mud-list-item").Single(x => x.TextContent.Contains("The Matrix (1999)")).Click();

        cut.WaitForAssertion(() =>
        {
            var dialog = cut.FindComponent<MovieDetailsDialog>().Instance;
            var detailsPanel = cut.FindComponent<MovieDetailsPanel>().Instance;

            dialog.Visible.Should().BeTrue();
            detailsPanel.SelectedMovie.Should().NotBeNull();
        }, timeout: TimeSpan.FromSeconds(2));

        await cut.InvokeAsync(() => cut.FindComponent<MovieDetailsDialog>().Instance.VisibleChanged.InvokeAsync(false));

        cut.WaitForAssertion(() =>
        {
            var dialog = cut.FindComponent<MovieDetailsDialog>().Instance;

            dialog.Visible.Should().BeFalse();
            cut.FindComponents<MovieDetailsPanel>().Should().BeEmpty();
        }, timeout: TimeSpan.FromSeconds(2));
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

    private IRenderedComponent<MainLayout> RenderHomePage()
    {
        return RenderComponent<MainLayout>(parameters => parameters.Add(layout => layout.Body, builder =>
        {
            builder.OpenComponent<Home>(0);
            builder.CloseComponent();
        }));
    }
}
