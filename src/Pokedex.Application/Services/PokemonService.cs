using Pokedex.Application.Abstractions;
using Pokedex.Application.Contracts;

namespace Pokedex.Application.Services;

public sealed class PokemonService(IPokeApiGateway gateway)
{
    public async Task<PagedResponse<PokemonSummary>> GetPageAsync(
        int page, int pageSize, string? type, CancellationToken cancellationToken)
    {
        var offset = (page - 1) * pageSize;

        if (string.IsNullOrWhiteSpace(type))
        {
            var slice = await gateway.GetPokemonSliceAsync(offset, pageSize, cancellationToken);
            return new PagedResponse<PokemonSummary>(page, pageSize, slice.TotalCount, slice.Items);
        }

        // PokéAPI returns every Pokémon of a type at once, so this page is built in memory.
        var typeRecord = await gateway.GetTypeAsync(Normalize(type), cancellationToken);
        var items = typeRecord.Pokemon.Skip(offset).Take(pageSize).ToList();
        return new PagedResponse<PokemonSummary>(page, pageSize, typeRecord.Pokemon.Count, items);
    }

    public async Task<PokemonDetails> GetAsync(string idOrName, CancellationToken cancellationToken)
    {
        var pokemon = await gateway.GetPokemonAsync(Normalize(idOrName), cancellationToken);
        return pokemon.Details;
    }

    public async Task<PokemonStatsResponse> GetStatsAsync(string idOrName, CancellationToken cancellationToken)
    {
        var details = await GetAsync(idOrName, cancellationToken);
        return new PokemonStatsResponse(details.Id, details.Name, details.Stats.Sum(stat => stat.BaseValue), details.Stats);
    }

    public async Task<EvolutionStage> GetEvolutionChainAsync(string idOrName, CancellationToken cancellationToken)
    {
        var pokemon = await gateway.GetPokemonAsync(Normalize(idOrName), cancellationToken);
        return await gateway.GetEvolutionChainAsync(pokemon.SpeciesId, cancellationToken);
    }

    private static string Normalize(string value) => value.Trim().ToLowerInvariant();
}
