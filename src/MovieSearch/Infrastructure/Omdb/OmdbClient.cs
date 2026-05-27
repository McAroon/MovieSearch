using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;

namespace MovieSearch.Infrastructure.Omdb;

public sealed class OmdbClient(HttpClient httpClient, IOptions<OmdbOptions> options) : IOmdbClient
{
    private readonly OmdbOptions _options = options.Value;

    public async Task<IReadOnlyList<OmdbMovieSearchItem>> SearchByTitleAsync(string title, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            throw new InvalidOperationException("OMDb API key is not configured.");
        }

        var url = BuildUrl($"?apikey={Uri.EscapeDataString(_options.ApiKey)}&s={Uri.EscapeDataString(title.Trim())}");
        var response = await httpClient.GetFromJsonAsync<OmdbSearchResponse>(url, cancellationToken);

        if (response is null || !string.Equals(response.Response, "True", StringComparison.OrdinalIgnoreCase) || response.Search is null)
        {
            return [];
        }

        return response.Search
            .Where(x => !string.IsNullOrWhiteSpace(x.ImdbId))
            .Select(x => new OmdbMovieSearchItem(
                x.ImdbId!,
                x.Title ?? string.Empty,
                x.Year ?? string.Empty,
                x.Type ?? string.Empty,
                NormalizePoster(x.Poster)))
            .ToArray();
    }

    public async Task<OmdbMovieDetails?> GetByImdbIdAsync(string imdbId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            throw new InvalidOperationException("OMDb API key is not configured.");
        }

        var url = BuildUrl($"?apikey={Uri.EscapeDataString(_options.ApiKey)}&i={Uri.EscapeDataString(imdbId.Trim())}&plot=full");
        var response = await httpClient.GetFromJsonAsync<OmdbDetailsResponse>(url, cancellationToken);

        if (response is null || !string.Equals(response.Response, "True", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return new OmdbMovieDetails(
            response.ImdbId ?? string.Empty,
            response.Title ?? string.Empty,
            response.Year ?? string.Empty,
            response.Rated ?? string.Empty,
            response.Runtime ?? string.Empty,
            response.Genre ?? string.Empty,
            response.Director ?? string.Empty,
            response.Plot ?? string.Empty,
            response.Language ?? string.Empty,
            response.Country ?? string.Empty,
            response.ImdbRating ?? string.Empty,
            NormalizePoster(response.Poster));
    }

    private string BuildUrl(string query)
    {
        var baseUrl = string.IsNullOrWhiteSpace(_options.BaseUrl) ? "https://www.omdbapi.com/" : _options.BaseUrl;
        if (!baseUrl.EndsWith("/", StringComparison.Ordinal))
        {
            baseUrl += "/";
        }

        return $"{baseUrl.TrimEnd('/')}/?{query.TrimStart('?')}";
    }

    private static string NormalizePoster(string? poster)
        => string.Equals(poster, "N/A", StringComparison.OrdinalIgnoreCase) ? string.Empty : poster ?? string.Empty;

    private sealed class OmdbSearchResponse
    {
        [JsonPropertyName("Search")]
        public List<OmdbSearchItemResponse>? Search { get; set; }

        public string? Response { get; set; }
    }

    private sealed class OmdbSearchItemResponse
    {
        [JsonPropertyName("imdbID")]
        public string? ImdbId { get; set; }

        public string? Title { get; set; }
        public string? Year { get; set; }
        public string? Type { get; set; }
        public string? Poster { get; set; }
    }

    private sealed class OmdbDetailsResponse
    {
        [JsonPropertyName("imdbID")]
        public string? ImdbId { get; set; }

        public string? Title { get; set; }
        public string? Year { get; set; }
        public string? Rated { get; set; }
        public string? Runtime { get; set; }
        public string? Genre { get; set; }
        public string? Director { get; set; }
        public string? Plot { get; set; }
        public string? Language { get; set; }
        public string? Country { get; set; }
        public string? Poster { get; set; }

        [JsonPropertyName("imdbRating")]
        public string? ImdbRating { get; set; }

        public string? Response { get; set; }
    }
}
