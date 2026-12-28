FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

# Restore first, so dependencies stay cached while only code changes.
COPY src/Pokedex.Application/*.csproj src/Pokedex.Application/
COPY src/Pokedex.Infrastructure/*.csproj src/Pokedex.Infrastructure/
COPY src/Pokedex.Api/*.csproj src/Pokedex.Api/
RUN dotnet restore src/Pokedex.Api/Pokedex.Api.csproj

COPY src/ src/
RUN dotnet publish src/Pokedex.Api/Pokedex.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Pokedex.Api.dll"]
