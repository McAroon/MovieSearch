using MovieSearch.Infrastructure.Omdb;
using MovieSearch.Shared.Features.Movies;

namespace MovieSearch.Features.Movies.Details;

public sealed class GetMovieDetailsHandler(IOmdbClient omdbClient)
{
    public async Task<MovieDetails?> HandleAsync(GetMovieDetailsQuery query, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(query.ImdbId);

        var details = await omdbClient.GetByImdbIdAsync(query.ImdbId, cancellationToken);
        return details is null
            ? null
            : new MovieDetails(
                details.ImdbId,
                details.Title,
                details.Year,
                details.Rated,
                details.Runtime,
                details.Genre,
                details.Director,
                details.Plot,
                details.Language,
                details.Country,
                details.ImdbRating,
                details.PosterUrl);
    }
}
