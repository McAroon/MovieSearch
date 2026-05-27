using Microsoft.EntityFrameworkCore;
using MovieSearch.Data.Entities;

namespace MovieSearch.Data;

public sealed class MovieSearchDbContext(DbContextOptions<MovieSearchDbContext> options) : DbContext(options)
{
    public DbSet<SearchQueryEntity> SearchQueries => Set<SearchQueryEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var searchQuery = modelBuilder.Entity<SearchQueryEntity>();

        searchQuery.HasKey(x => x.Id);
        searchQuery.Property(x => x.Query).HasMaxLength(200).IsRequired();
        searchQuery.Property(x => x.NormalizedQuery).HasMaxLength(200).IsRequired();
        searchQuery.Property(x => x.LastSearchedAtUtc).IsRequired();
        searchQuery.HasIndex(x => x.NormalizedQuery).IsUnique();
    }
}
