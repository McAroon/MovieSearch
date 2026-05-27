# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["MovieSearch.slnx", "./"]
COPY ["src/MovieSearch/MovieSearch.csproj", "src/MovieSearch/"]
COPY ["src/MovieSearch.Client/MovieSearch.Client.csproj", "src/MovieSearch.Client/"]
COPY ["src/MovieSearch.Shared/MovieSearch.Shared.csproj", "src/MovieSearch.Shared/"]

RUN dotnet restore "src/MovieSearch/MovieSearch.csproj"

COPY . .
RUN dotnet publish "src/MovieSearch/MovieSearch.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "MovieSearch.dll"]
