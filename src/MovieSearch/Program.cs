using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;
using MovieSearch.Components;
using MovieSearch.Data;
using MovieSearch.Features.Movies.Details;
using MovieSearch.Features.Movies.Search;
using MovieSearch.Features.SearchHistory.GetRecent;
using MovieSearch.Features.SearchHistory.Record;
using MovieSearch.Infrastructure.ClientAdapters;
using MovieSearch.Infrastructure.Omdb;
using MovieSearch.Shared.Features.Movies;
using MovieSearch.Shared.Features.SearchHistory;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMudServices();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

builder.Services.Configure<OmdbOptions>(builder.Configuration.GetSection(OmdbOptions.SectionName));
builder.Services.AddHttpClient<IOmdbClient, OmdbClient>();
builder.Services.AddDbContext<MovieSearchDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("MovieSearch")));

builder.Services.AddScoped<SearchMoviesHandler>();
builder.Services.AddScoped<SearchMoviesWithHistoryHandler>();
builder.Services.AddScoped<GetMovieDetailsHandler>();
builder.Services.AddScoped<GetRecentSearchesHandler>();
builder.Services.AddScoped<RecordSearchQueryHandler>();

builder.Services.AddScoped<IMoviesApiClient, ServerMoviesApiClient>();
builder.Services.AddScoped<ISearchHistoryApiClient, ServerSearchHistoryApiClient>();


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<MovieSearchDbContext>();
    dbContext.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(MovieSearch.Client._Imports).Assembly);

app.MapSearchMoviesEndpoints();
app.MapMovieDetailsEndpoints();
app.MapGetRecentSearchesEndpoints();

app.Run();
