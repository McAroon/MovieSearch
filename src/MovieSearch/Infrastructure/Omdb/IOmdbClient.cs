namespace MovieSearch.Infrastructure.Omdb;

public interface IOmdbClient
{
    Task<IReadOnlyList<OmdbMovieSearchItem>> SearchByTitleAsync(string title, CancellationToken cancellationToken);
    Task<OmdbMovieDetails?> GetByImdbIdAsync(string imdbId, CancellationToken cancellationToken);
}

public sealed record OmdbMovieSearchItem(
    string ImdbId,
    string Title,
    string Year,
    string Type,
    string PosterUrl);

public sealed record OmdbMovieDetails(
    string ImdbId,
    string Title,
    string Year,
    string Rated,
    string Runtime,
    string Genre,
    string Director,
    string Plot,
    string Language,
    string Country,
    string ImdbRating,
    string PosterUrl);
