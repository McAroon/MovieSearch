using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;
using MovieSearch.Client.Features.Movies;
using MovieSearch.Client.Features.SearchHistory;
using MovieSearch.Shared.Features.Movies;
using MovieSearch.Shared.Features.SearchHistory;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddMudServices();
builder.Services.AddScoped(_ => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped<IMoviesApiClient, MoviesApiClient>();
builder.Services.AddScoped<ISearchHistoryApiClient, SearchHistoryApiClient>();

await builder.Build().RunAsync();
