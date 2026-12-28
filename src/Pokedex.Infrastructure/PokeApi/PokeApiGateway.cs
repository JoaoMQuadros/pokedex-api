using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using Pokedex.Application.Abstractions;
using Pokedex.Application.Contracts;
using Pokedex.Application.Exceptions;
using Polly.CircuitBreaker;
using Polly.Timeout;

namespace Pokedex.Infrastructure.PokeApi;

public sealed class PokeApiGateway(HttpClient httpClient, HybridCache cache, ILogger<PokeApiGateway> logger)
    : IPokeApiGateway
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true
    };

    public Task<PagedSlice> GetPokemonSliceAsync(int offset, int limit, CancellationToken cancellationToken) =>
        GetCachedAsync<ResourceListResponse, PagedSlice>(
            $"pokemon?offset={offset}&limit={limit}", "Pokemon page", offset.ToString(),
            response => response.ToSlice(), cancellationToken);

    public Task<PokemonRecord> GetPokemonAsync(string idOrName, CancellationToken cancellationToken) =>
        GetCachedAsync<PokemonResponse, PokemonRecord>(
            $"pokemon/{Uri.EscapeDataString(idOrName)}", "Pokemon", idOrName,
            response => response.ToRecord(), cancellationToken);

    public Task<IReadOnlyList<TypeSummary>> GetTypesAsync(CancellationToken cancellationToken) =>
        GetCachedAsync<ResourceListResponse, IReadOnlyList<TypeSummary>>(
            "type?limit=100", "Type list", "all",
            response => response.Results.Select(type => new TypeSummary(type.Id, type.Name)).ToList(),
            cancellationToken);

    public Task<TypeRecord> GetTypeAsync(string idOrName, CancellationToken cancellationToken) =>
        GetCachedAsync<TypeResponse, TypeRecord>(
            $"type/{Uri.EscapeDataString(idOrName)}", "Type", idOrName,
            response => response.ToRecord(), cancellationToken);

    public Task<AbilityDetails> GetAbilityAsync(string idOrName, CancellationToken cancellationToken) =>
        GetCachedAsync<AbilityResponse, AbilityDetails>(
            $"ability/{Uri.EscapeDataString(idOrName)}", "Ability", idOrName,
            response => response.ToDetails(), cancellationToken);

    public async Task<EvolutionStage> GetEvolutionChainAsync(int speciesId, CancellationToken cancellationToken)
    {
        var chainId = await GetCachedAsync<SpeciesResponse, int>(
            $"pokemon-species/{speciesId}", "Species", speciesId.ToString(),
            response => response.EvolutionChain is { } chain
                ? ResourceUrl.GetId(chain.Url)
                : throw new ResourceNotFoundException("Evolution chain of species", speciesId.ToString()),
            cancellationToken);

        return await GetCachedAsync<EvolutionChainResponse, EvolutionStage>(
            $"evolution-chain/{chainId}", "Evolution chain", chainId.ToString(),
            response => response.Chain.ToStage(), cancellationToken);
    }

    // Caches the mapped result, which is much smaller than the PokéAPI payload.
    // Failures throw, so they are never cached.
    private async Task<TResult> GetCachedAsync<TResponse, TResult>(
        string path, string resource, string key,
        Func<TResponse, TResult> map, CancellationToken cancellationToken) =>
        await cache.GetOrCreateAsync(
            $"pokeapi:{path}",
            async token => map(await FetchAsync<TResponse>(path, resource, key, token)),
            cancellationToken: cancellationToken);

    private async Task<TResponse> FetchAsync<TResponse>(
        string path, string resource, string key, CancellationToken cancellationToken)
    {
        logger.LogInformation("Cache miss. Requesting {Path} from PokéAPI", path);

        try
        {
            using var response = await httpClient.GetAsync(path, cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                throw new ResourceNotFoundException(resource, key);
            }

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<TResponse>(JsonOptions, cancellationToken)
                ?? throw new ExternalServiceException("PokéAPI returned an empty response.");
        }
        catch (TimeoutRejectedException exception)
        {
            throw new ExternalServiceException("PokéAPI took too long to respond.", true, exception);
        }
        catch (Exception exception) when (exception is HttpRequestException or BrokenCircuitException or JsonException)
        {
            throw new ExternalServiceException("PokéAPI is unavailable or returned an invalid response.", false, exception);
        }
    }
}
