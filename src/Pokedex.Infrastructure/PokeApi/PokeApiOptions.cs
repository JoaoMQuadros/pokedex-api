using System.ComponentModel.DataAnnotations;

namespace Pokedex.Infrastructure.PokeApi;

public sealed class PokeApiOptions
{
    public const string SectionName = "PokeApi";

    [Required, Url]
    public string BaseUrl { get; set; } = "https://pokeapi.co/api/v2/";

    [Range(1, 1440)]
    public int CacheMinutes { get; set; } = 60;
}
