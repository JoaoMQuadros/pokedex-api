namespace Pokedex.Application.Contracts;

public sealed record PagedResponse<T>(int Page, int PageSize, int TotalCount, IReadOnlyList<T> Items)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}

public sealed record PokemonSummary(int Id, string Name);

public sealed record PokemonDetails(
    int Id,
    string Name,
    int HeightInDecimetres,
    int WeightInHectograms,
    string? SpriteUrl,
    IReadOnlyList<string> Types,
    IReadOnlyList<PokemonAbility> Abilities,
    IReadOnlyList<PokemonStat> Stats);

public sealed record PokemonAbility(string Name, bool IsHidden);

public sealed record PokemonStat(string Name, int BaseValue, int Effort);

public sealed record PokemonStatsResponse(int Id, string Name, int Total, IReadOnlyList<PokemonStat> Stats);
