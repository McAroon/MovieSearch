namespace MovieSearch.Features.SearchHistory.GetRecent;

public static class GetRecentSearchesEndpoints
{
    public static IEndpointRouteBuilder MapGetRecentSearchesEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/search-history", async (GetRecentSearchesHandler handler, CancellationToken cancellationToken) =>
            {
                var result = await handler.HandleAsync(new GetRecentSearchesQuery(), cancellationToken);
                return Results.Ok(result);
            })
            .WithName("GetRecentSearches")
            .WithTags("SearchHistory");

        return app;
    }
}
