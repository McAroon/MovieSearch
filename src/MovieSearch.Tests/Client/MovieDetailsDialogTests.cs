using Bunit;
using FluentAssertions;
using MudBlazor;
using MudBlazor.Services;
using MovieSearch.Client.Components.Home;
using MovieSearch.Shared.Features.Movies;
using MudBlazor.Extensions;

namespace MovieSearch.Tests.Client;

public sealed class MovieDetailsDialogTests : TestContext
{
    [Fact]
    public void Visible_parameter_should_control_dialog_rendering()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddMudServices();

        var cut = RenderComponent<MovieDetailsDialog>(parameters => parameters
            .Add(x => x.Visible, false)
            .Add(x => x.IsLoadingDetails, false)
            .Add(x => x.SelectedMovie, CreateMatrixDetails()));

        var dialog = cut.FindComponent<MudDialog>();
        dialog.Instance.GetState(x => x.Visible).Should().BeFalse();

        cut.SetParametersAndRender(parameters => parameters.Add(x => x.Visible, true));

        cut.FindComponent<MudDialog>().Instance.GetState(x => x.Visible).Should().BeTrue();
    }

    [Fact]
    public async Task MudDialog_visible_changed_should_propagate_to_parent_callback()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddMudServices();

        var changedValue = true;

        var cut = RenderComponent<MovieDetailsDialog>(parameters => parameters
            .Add(x => x.Visible, true)
            .Add(x => x.IsLoadingDetails, false)
            .Add(x => x.SelectedMovie, CreateMatrixDetails())
            .Add(x => x.VisibleChanged, value => changedValue = value));

        await cut.InvokeAsync(() => cut.FindComponent<MudDialog>().Instance.VisibleChanged.InvokeAsync(false));

        changedValue.Should().BeFalse();
    }

    [Fact]
    public void Dialog_options_should_use_full_width_with_large_max_width()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddMudServices();

        var cut = RenderComponent<MovieDetailsDialog>(parameters => parameters
            .Add(x => x.Visible, true)
            .Add(x => x.IsLoadingDetails, true));

        var options = cut.FindComponent<MudDialog>().Instance.Options;

        options.Should().NotBeNull();
        options!.FullWidth.Should().BeTrue();
        options.MaxWidth.Should().Be(MaxWidth.Large);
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
