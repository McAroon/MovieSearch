# AGENTS.md

## Project Overview

MovieSearch is a .NET application that allows users to search for movies. It uses the OMDB API to fetch movie data.

### Tech Stack
- `.NET` solution (`MovieSearch.slnx`)
- Project layout:
  - `src/MovieSearch/`: the main application
  - `src/MovieSearch.Client/`: the Blazor WebAssembly client
  - `src/MovieSearch.Shared/`: shared contracts and DTOs
  - `src/MovieSearch.Tests/`: unit and component tests

### Key Technologies
- .NET 10
- Blazor
- Entity Framework Core
- SQLite
- Mudblazor

## Common Commands

Use PowerShell from repository root.

```powershell
# Install packages
dotnet restore MovieSearch.slnx

# Build solution
dotnet build MovieSearch.slnx -c Debug

# Build solution, display warnings and errors
dotnet build MovieSearch.slnx -c Debug -consoleloggerparameters:"Summary;Verbosity=normal" -m -p:"WarnLevel=5;EnforceCodeStyleInBuild=true" -t:"clean,build"

# Starts the application
dotnet run --project src/MovieSearch/MovieSearch.csproj

# Starts the application with hot reload enabled
dotnet watch run --project src/MovieSearch/MovieSearch.csproj

# Add a new EF Core migration
dotnet ef migrations add "MigrationName" --project MovieSearch

# Apply pending migrations
dotnet ef database update --project MovieSearch

# Run unit tests
dotnet test "MovieSearch.slnx" -c Debug

```

## Coding Standards

### C#/.NET
- Use nullable reference types.
- Prefer async APIs for I/O-bound work.
- Use dependency injection over static/global state.
- Follow the code style settings specified in `.editorconfig`.
- When null-coalescing a default value for an Enumerable, use `[]` instead of `Enumerable.Empty`.

### Architecture (Required)
- Use Vertical Slice Architecture for server features.
- Use CQRS for application behavior: commands for writes and queries for reads.
- Each server feature slice must be feature-first and self-contained, with contracts, handlers, and endpoint mapping in the same slice.
- Do not mix read and write responsibilities in a single service or handler.
- Keep infrastructure concerns (EF Core, external API clients, persistence wiring) under infrastructure/data folders and inject them into slice handlers.

## Safety and Guardrails

- Never commit secrets, tokens, or connection strings.
- Avoid destructive commands unless explicitly requested.
- Do not modify unrelated files "while here."
- Flag schema/API breaking changes clearly.

## Agent Output Format

When reporting work, include:
1. What changed
2. Why it changed
3. How it was validated
4. Any risks or follow-ups

Example:
- **Changed:** Added null-check in order processor and test for missing customer ID.
- **Why:** Prevent runtime exception from malformed payloads.
- **Validated:** `dotnet build` + targeted test project.
- **Risk:** Low; behavior only changes for invalid input.
