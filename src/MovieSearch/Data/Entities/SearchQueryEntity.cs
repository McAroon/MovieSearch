namespace MovieSearch.Data.Entities;

public sealed class SearchQueryEntity
{
    public int Id { get; set; }
    public string Query { get; set; } = string.Empty;
    public string NormalizedQuery { get; set; } = string.Empty;
    public DateTime LastSearchedAtUtc { get; set; }
}
