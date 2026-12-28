using Pokedex.Application.Abstractions;
using Pokedex.Application.Contracts;

namespace Pokedex.Infrastructure.PokeApi;

internal static class PokeApiMapper
{
    public static PagedSlice ToSlice(this ResourceListResponse response) =>
        new(response.Count, response.Results.Select(ToSummary).ToList());

    public static PokemonRecord ToRecord(this PokemonResponse response) => new(
        new PokemonDetails(
            response.Id,
            response.Name,
            response.Height,
            response.Weight,
            response.Sprites.FrontDefault,
            response.Types.Select(slot => slot.Type.Name).ToList(),
            response.Abilities.Select(slot => new PokemonAbility(slot.Ability.Name, slot.IsHidden)).ToList(),
            response.Stats.Select(slot => new PokemonStat(slot.Stat.Name, slot.BaseStat, slot.Effort)).ToList()),
        response.Species.Id);

    public static TypeRecord ToRecord(this TypeResponse response)
    {
        var pokemon = response.Pokemon.Select(entry => ToSummary(entry.Pokemon)).ToList();
        var relations = response.DamageRelations;

        var details = new TypeDetails(
            response.Id,
            response.Name,
            pokemon.Count,
            Names(relations.DoubleDamageTo),
            Names(relations.DoubleDamageFrom),
            Names(relations.HalfDamageTo),
            Names(relations.HalfDamageFrom),
            Names(relations.NoDamageTo),
            Names(relations.NoDamageFrom));

        return new TypeRecord(details, pokemon);
    }

    public static AbilityDetails ToDetails(this AbilityResponse response) => new(
        response.Id,
        response.Name,
        response.EffectEntries.FirstOrDefault(entry => entry.Language.Name == "en")?.ShortEffect,
        response.Pokemon.Select(entry => ToSummary(entry.Pokemon)).ToList());

    public static EvolutionStage ToStage(this ChainLinkResponse link) => new(
        link.Species.Id,
        link.Species.Name,
        // PokéAPI repeats the same condition for several game versions.
        link.EvolutionDetails.Select(ToCondition).Distinct().ToList(),
        link.EvolvesTo.Select(ToStage).ToList());

    private static EvolutionCondition ToCondition(EvolutionDetailResponse detail) => new(
        detail.Trigger.Name,
        detail.MinLevel,
        detail.Item?.Name,
        detail.HeldItem?.Name,
        detail.MinHappiness,
        string.IsNullOrEmpty(detail.TimeOfDay) ? null : detail.TimeOfDay);

    private static PokemonSummary ToSummary(NamedResource resource) => new(resource.Id, resource.Name);

    private static List<string> Names(IEnumerable<NamedResource> resources) =>
        resources.Select(resource => resource.Name).ToList();
}
