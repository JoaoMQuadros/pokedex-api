namespace Pokedex.Application.Contracts;

public sealed record AbilityDetails(int Id, string Name, string? Effect, IReadOnlyList<PokemonSummary> Pokemon);

public sealed record TypeSummary(int Id, string Name);

public sealed record TypeDetails(
    int Id,
    string Name,
    int PokemonCount,
    IReadOnlyList<string> DoubleDamageTo,
    IReadOnlyList<string> DoubleDamageFrom,
    IReadOnlyList<string> HalfDamageTo,
    IReadOnlyList<string> HalfDamageFrom,
    IReadOnlyList<string> NoDamageTo,
    IReadOnlyList<string> NoDamageFrom);

public sealed record EvolutionStage(
    int SpeciesId,
    string Name,
    IReadOnlyList<EvolutionCondition> Conditions,
    IReadOnlyList<EvolutionStage> EvolvesTo);

public sealed record EvolutionCondition(
    string Trigger,
    int? MinLevel,
    string? Item,
    string? HeldItem,
    int? MinHappiness,
    string? TimeOfDay);
