namespace Pokedex.Infrastructure.PokeApi;

// Only the fields this API needs. Names map from snake_case by the serializer options.

internal sealed record NamedResource(string Name, string Url)
{
    // PokéAPI references end with the numeric identifier, e.g. ".../pokemon/25/".
    public int Id => ResourceUrl.GetId(Url);
}

internal sealed record ResourceReference(string Url);

internal static class ResourceUrl
{
    public static int GetId(string url) => int.Parse(url.TrimEnd('/').Split('/')[^1]);
}

internal sealed record ResourceListResponse(int Count, List<NamedResource> Results);

internal sealed record PokemonResponse(
    int Id,
    string Name,
    int Height,
    int Weight,
    SpritesResponse Sprites,
    NamedResource Species,
    List<TypeSlotResponse> Types,
    List<AbilitySlotResponse> Abilities,
    List<StatSlotResponse> Stats);

internal sealed record SpritesResponse(string? FrontDefault);

internal sealed record TypeSlotResponse(NamedResource Type);

internal sealed record AbilitySlotResponse(NamedResource Ability, bool IsHidden);

internal sealed record StatSlotResponse(NamedResource Stat, int BaseStat, int Effort);

internal sealed record TypeResponse(
    int Id,
    string Name,
    DamageRelationsResponse DamageRelations,
    List<TypePokemonResponse> Pokemon);

internal sealed record DamageRelationsResponse(
    List<NamedResource> DoubleDamageTo,
    List<NamedResource> DoubleDamageFrom,
    List<NamedResource> HalfDamageTo,
    List<NamedResource> HalfDamageFrom,
    List<NamedResource> NoDamageTo,
    List<NamedResource> NoDamageFrom);

internal sealed record TypePokemonResponse(NamedResource Pokemon);

internal sealed record AbilityResponse(
    int Id,
    string Name,
    List<EffectEntryResponse> EffectEntries,
    List<TypePokemonResponse> Pokemon);

internal sealed record EffectEntryResponse(string ShortEffect, NamedResource Language);

internal sealed record SpeciesResponse(ResourceReference? EvolutionChain);

internal sealed record EvolutionChainResponse(ChainLinkResponse Chain);

internal sealed record ChainLinkResponse(
    NamedResource Species,
    List<EvolutionDetailResponse> EvolutionDetails,
    List<ChainLinkResponse> EvolvesTo);

internal sealed record EvolutionDetailResponse(
    NamedResource Trigger,
    int? MinLevel,
    NamedResource? Item,
    NamedResource? HeldItem,
    int? MinHappiness,
    string? TimeOfDay);
