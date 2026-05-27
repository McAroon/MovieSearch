using System.Net.Http.Json;
using MovieSearch.Shared.Features.Movies;

namespace MovieSearch.Client.Features.Movies;

public sealed class MoviesApiClient(HttpClient httpClient) : IMoviesApiClient
{
    public async Task<IReadOnlyList<MovieSearchItem>> SearchAsync(string title, CancellationToken cancellationToken = default)
    {
        var url = $"api/movies/search?title={Uri.EscapeDataString(title.Trim())}";
        return await httpClient.GetFromJsonAsync<IReadOnlyList<MovieSearchItem>>(url, cancellationToken) ?? [];
    }

    public Task<MovieDetails?> GetDetailsAsync(string imdbId, CancellationToken cancellationToken = default)
        => httpClient.GetFromJsonAsync<MovieDetails>($"api/movies/{Uri.EscapeDataString(imdbId)}", cancellationToken);
}
