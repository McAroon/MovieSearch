using MovieSearch.Features.SearchHistory.GetRecent;
using MovieSearch.Shared.Features.SearchHistory;

namespace MovieSearch.Infrastructure.ClientAdapters;

public sealed class ServerSearchHistoryApiClient(
    GetRecentSearchesHandler getRecentSearchesHandler) : ISearchHistoryApiClient
{
    public Task<IReadOnlyList<string>> GetRecentAsync(CancellationToken cancellationToken = default)
        => getRecentSearchesHandler.HandleAsync(new GetRecentSearchesQuery(), cancellationToken);
}
