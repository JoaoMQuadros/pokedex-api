using Pokedex.Application.Contracts;

namespace Pokedex.Application.Abstractions;

/// <summary>
/// Read access to the external Pokémon catalog. It keeps the application layer
/// independent from HTTP and from the PokéAPI response format.
/// </summary>
public interface IPokeApiGateway
{
    Task<PagedSlice> GetPokemonSliceAsync(int offset, int limit, CancellationToken cancellationToken);

    Task<PokemonRecord> GetPokemonAsync(string idOrName, CancellationToken cancellationToken);

    Task<IReadOnlyList<TypeSummary>> GetTypesAsync(CancellationToken cancellationToken);

    Task<TypeRecord> GetTypeAsync(string idOrName, CancellationToken cancellationToken);

    Task<AbilityDetails> GetAbilityAsync(string idOrName, CancellationToken cancellationToken);

    Task<EvolutionStage> GetEvolutionChainAsync(int speciesId, CancellationToken cancellationToken);
}

public sealed record PagedSlice(int TotalCount, IReadOnlyList<PokemonSummary> Items);

public sealed record PokemonRecord(PokemonDetails Details, int SpeciesId);

public sealed record TypeRecord(TypeDetails Details, IReadOnlyList<PokemonSummary> Pokemon);
