using MovieSearch.Features.SearchHistory.Record;
using MovieSearch.Shared.Features.SearchHistory;
using MovieSearch.Shared.Features.Movies;

namespace MovieSearch.Features.Movies.Search;

public sealed class SearchMoviesWithHistoryHandler(
    SearchMoviesHandler searchMoviesHandler,
    RecordSearchQueryHandler recordSearchQueryHandler)
{
    public async Task<IReadOnlyList<MovieSearchItem>> HandleAsync(SearchMoviesQuery query, CancellationToken cancellationToken)
    {
        var result = await searchMoviesHandler.HandleAsync(query, cancellationToken);
        await recordSearchQueryHandler.HandleAsync(new RecordSearchQueryRequest(query.Title), cancellationToken);
        return result;
    }
}
