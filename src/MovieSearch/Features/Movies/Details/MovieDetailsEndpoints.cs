namespace MovieSearch.Features.Movies.Details;

public static class MovieDetailsEndpoints
{
    public static IEndpointRouteBuilder MapMovieDetailsEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/movies/{imdbId}", async (string imdbId, GetMovieDetailsHandler handler, CancellationToken cancellationToken) =>
            {
                if (string.IsNullOrWhiteSpace(imdbId))
                {
                    return Results.BadRequest("IMDb id is required.");
                }

                var result = await handler.HandleAsync(new GetMovieDetailsQuery(imdbId), cancellationToken);
                return result is null ? Results.NotFound() : Results.Ok(result);
            })
            .WithName("GetMovieDetails")
            .WithTags("Movies");

        return app;
    }
}
