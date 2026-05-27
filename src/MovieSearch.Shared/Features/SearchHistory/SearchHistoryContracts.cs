namespace MovieSearch.Shared.Features.SearchHistory;

public interface ISearchHistoryApiClient
{
    Task<IReadOnlyList<string>> GetRecentAsync(CancellationToken cancellationToken = default);
}

public sealed record RecordSearchQueryRequest(string Query);
