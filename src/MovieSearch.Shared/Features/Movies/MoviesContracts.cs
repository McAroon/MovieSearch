namespace MovieSearch.Shared.Features.Movies;

public interface IMoviesApiClient
{
    Task<IReadOnlyList<MovieSearchItem>> SearchAsync(string title, CancellationToken cancellationToken = default);
    Task<MovieDetails?> GetDetailsAsync(string imdbId, CancellationToken cancellationToken = default);
}

public sealed record MovieSearchItem(string ImdbId, string Title, string Year, string Type, string PosterUrl);

public sealed record MovieDetails(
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
