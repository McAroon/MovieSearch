using System.Net;
using System.Text;
using FluentAssertions;
using Microsoft.Extensions.Options;
using MovieSearch.Infrastructure.Omdb;

namespace MovieSearch.Tests.Infrastructure.Omdb;

public sealed class OmdbClientTests
{
    [Fact]
    public async Task SearchByTitleAsync_should_map_payload()
    {
        var handler = new StubHttpMessageHandler("{" +
            "\"Search\":[{\"Title\":\"The Matrix\",\"Year\":\"1999\",\"imdbID\":\"tt0133093\",\"Type\":\"movie\",\"Poster\":\"https://img\"}]," +
            "\"Response\":\"True\"}");
        var httpClient = new HttpClient(handler);
        var options = Options.Create(new OmdbOptions { ApiKey = "abc", BaseUrl = "https://www.omdbapi.com/" });
        var client = new OmdbClient(httpClient, options);

        var result = await client.SearchByTitleAsync("matrix", CancellationToken.None);

        result.Should().ContainSingle();
        result[0].Title.Should().Be("The Matrix");
        handler.LastRequestUri.Should().Be("https://www.omdbapi.com/?apikey=abc&s=matrix");
    }

    private sealed class StubHttpMessageHandler(string body) : HttpMessageHandler
    {
        public string? LastRequestUri { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            LastRequestUri = request.RequestUri?.ToString();

            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            };

            return Task.FromResult(response);
        }
    }
}
