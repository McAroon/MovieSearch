using MovieSearch.Features.Movies.Details;
using MovieSearch.Features.Movies.Search;
using MovieSearch.Shared.Features.Movies;

namespace MovieSearch.Infrastructure.ClientAdapters;

public sealed class ServerMoviesApiClient(
    SearchMoviesWithHistoryHandler searchMoviesWithHistoryHandler,
    GetMovieDetailsHandler getMovieDetailsHandler) : IMoviesApiClient
{
    public Task<IReadOnlyList<MovieSearchItem>> SearchAsync(string title, CancellationToken cancellationToken = default)
        => searchMoviesWithHistoryHandler.HandleAsync(new SearchMoviesQuery(title), cancellationToken);

    public Task<MovieDetails?> GetDetailsAsync(string imdbId, CancellationToken cancellationToken = default)
        => getMovieDetailsHandler.HandleAsync(new GetMovieDetailsQuery(imdbId), cancellationToken);
}
