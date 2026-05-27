using MovieSearch.Infrastructure.Omdb;
using MovieSearch.Shared.Features.Movies;

namespace MovieSearch.Features.Movies.Search;

public sealed class SearchMoviesHandler(IOmdbClient omdbClient)
{
    public async Task<IReadOnlyList<MovieSearchItem>> HandleAsync(SearchMoviesQuery query, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(query.Title);

        var movies = await omdbClient.SearchByTitleAsync(query.Title, cancellationToken);
        return movies
            .Select(x => new MovieSearchItem(x.ImdbId, x.Title, x.Year, x.Type, x.PosterUrl))
            .ToArray();
    }
}
