# MovieSearch

MovieSearch is a .NET 10 Blazor application that searches OMDb by title, shows detailed movie information, and persists the last five unique search queries in SQLite.

## Architecture

- Backend: Vertical Slice Architecture + CQRS
  - Query slices: `SearchMovies`, `GetMovieDetails`, `GetRecentSearches`
- Infrastructure:
  - EF Core + SQLite for search history persistence
  - OMDb typed HTTP client
- Frontend:
  - Blazor WebAssembly UI (served via InteractiveAuto host)

## Prerequisites

- .NET 10 SDK
- OMDb API key from https://www.omdbapi.com/apikey.aspx

## Configuration

Set OMDb API key with user secrets (recommended for local dev):

```powershell
cd src/MovieSearch
dotnet user-secrets init
dotnet user-secrets set "Omdb:ApiKey" "<your-api-key>"
```

Alternative: environment variable override

```powershell
$env:Omdb__ApiKey="<your-api-key>"
```

SQLite file is configured via connection string in `appsettings*.json`.

## Run locally

```powershell
dotnet restore MovieSearch.slnx
dotnet build MovieSearch.slnx -c Debug
dotnet run --project src/MovieSearch/MovieSearch.csproj
```

## Database migration commands

```powershell
dotnet ef migrations add "MigrationName" --project src/MovieSearch
dotnet ef database update --project src/MovieSearch
```

## Tests

```powershell
dotnet test src/MovieSearch.Tests/MovieSearch.Tests.csproj
```
