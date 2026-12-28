namespace Pokedex.Tests;

internal static class Payloads
{
    private const string Base = "https://pokeapi.co/api/v2";

    public const string Pikachu = $$"""
        {
          "id": 25, "name": "pikachu", "height": 4, "weight": 60,
          "sprites": { "front_default": "https://example.test/25.png" },
          "species": { "name": "pikachu", "url": "{{Base}}/pokemon-species/25/" },
          "types": [ { "type": { "name": "electric", "url": "{{Base}}/type/13/" } } ],
          "abilities": [ { "is_hidden": false, "ability": { "name": "static", "url": "{{Base}}/ability/9/" } } ],
          "stats": [
            { "base_stat": 35, "effort": 0, "stat": { "name": "hp", "url": "{{Base}}/stat/1/" } },
            { "base_stat": 90, "effort": 2, "stat": { "name": "speed", "url": "{{Base}}/stat/6/" } }
          ]
        }
        """;

    public const string SecondPage = $$"""
        { "count": 5, "results": [
            { "name": "venusaur", "url": "{{Base}}/pokemon/3/" },
            { "name": "charmander", "url": "{{Base}}/pokemon/4/" } ] }
        """;

    public const string ElectricType = $$"""
        {
          "id": 13, "name": "electric",
          "damage_relations": {
            "double_damage_to": [ { "name": "water", "url": "{{Base}}/type/11/" } ],
            "double_damage_from": [], "half_damage_to": [], "half_damage_from": [],
            "no_damage_to": [], "no_damage_from": []
          },
          "pokemon": [
            { "pokemon": { "name": "pikachu", "url": "{{Base}}/pokemon/25/" } },
            { "pokemon": { "name": "raichu", "url": "{{Base}}/pokemon/26/" } },
            { "pokemon": { "name": "magnemite", "url": "{{Base}}/pokemon/81/" } }
          ]
        }
        """;

    public const string PikachuSpecies = $$"""
        { "evolution_chain": { "url": "{{Base}}/evolution-chain/10/" } }
        """;

    public const string EvolutionChain = $$"""
        { "chain": {
            "species": { "name": "pichu", "url": "{{Base}}/pokemon-species/172/" },
            "evolution_details": [],
            "evolves_to": [ {
              "species": { "name": "pikachu", "url": "{{Base}}/pokemon-species/25/" },
              "evolution_details": [
                { "trigger": { "name": "level-up", "url": "{{Base}}/evolution-trigger/1/" }, "min_happiness": 220, "time_of_day": "" },
                { "trigger": { "name": "level-up", "url": "{{Base}}/evolution-trigger/1/" }, "min_happiness": 220, "time_of_day": "" }
              ],
              "evolves_to": []
            } ]
        } }
        """;
}
