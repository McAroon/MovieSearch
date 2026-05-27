namespace MovieSearch.Infrastructure.Omdb;

public sealed class OmdbOptions
{
    public const string SectionName = "Omdb";

    public string BaseUrl { get; set; } = "https://www.omdbapi.com/";
    public string ApiKey { get; set; } = string.Empty;
}
