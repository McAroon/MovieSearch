namespace MovieSearch.Features.Movies.Search;

public static class SearchMoviesEndpoints
{
    public static IEndpointRouteBuilder MapSearchMoviesEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/movies/search", async (string title, SearchMoviesWithHistoryHandler handler, CancellationToken cancellationToken) =>
            {
                if (string.IsNullOrWhiteSpace(title))
                {
                    return Results.BadRequest("Title is required.");
                }

                var result = await handler.HandleAsync(new SearchMoviesQuery(title), cancellationToken);
                return Results.Ok(result);
            })
            .WithName("SearchMovies")
            .WithTags("Movies");

        return app;
    }
}
