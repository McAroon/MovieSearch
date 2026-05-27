using System.Net.Http.Json;
using MovieSearch.Shared.Features.SearchHistory;

namespace MovieSearch.Client.Features.SearchHistory;

public sealed class SearchHistoryApiClient(HttpClient httpClient) : ISearchHistoryApiClient
{
    public async Task<IReadOnlyList<string>> GetRecentAsync(CancellationToken cancellationToken = default)
        => await httpClient.GetFromJsonAsync<IReadOnlyList<string>>("api/search-history", cancellationToken) ?? [];
}
