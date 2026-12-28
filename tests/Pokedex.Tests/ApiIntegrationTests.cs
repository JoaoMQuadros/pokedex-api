using System.Net;
using System.Net.Http.Json;
using Pokedex.Application.Contracts;

namespace Pokedex.Tests;

public sealed class ApiIntegrationTests : IDisposable
{
    private readonly ApiFactory _factory = new();
    private readonly HttpClient _client;

    public ApiIntegrationTests() => _client = _factory.CreateClient();

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task GetByName_ReturnsMappedPokemon()
    {
        var pokemon = await _client.GetFromJsonAsync<PokemonDetails>("/api/pokemon/Pikachu");

        Assert.NotNull(pokemon);
        Assert.Equal(25, pokemon.Id);
        Assert.Equal(["electric"], pokemon.Types);
        Assert.Equal("static", Assert.Single(pokemon.Abilities).Name);
    }

    [Fact]
    public async Task RepeatedQueries_CallPokeApiOnce()
    {
        await _client.GetAsync("/api/pokemon/pikachu");
        await _client.GetAsync("/api/pokemon/PIKACHU");
        await _client.GetAsync("/api/pokemon/pikachu/stats");

        Assert.Single(_factory.PokeApi.Requests);
    }

    [Fact]
    public async Task GetStats_ReturnsTotal()
    {
        var stats = await _client.GetFromJsonAsync<PokemonStatsResponse>("/api/pokemon/pikachu/stats");

        Assert.Equal(125, stats!.Total);
    }

    [Fact]
    public async Task GetPage_TranslatesPageIntoOffset()
    {
        var page = await _client.GetFromJsonAsync<PagedResponse<PokemonSummary>>("/api/pokemon?page=2&pageSize=2");

        Assert.Equal(5, page!.TotalCount);
        Assert.Equal(3, page.TotalPages);
        Assert.Equal([3, 4], page.Items.Select(item => item.Id));
    }

    [Fact]
    public async Task GetPage_FiltersByTypeAndPaginates()
    {
        var page = await _client.GetFromJsonAsync<PagedResponse<PokemonSummary>>(
            "/api/pokemon?type=electric&page=2&pageSize=2");

        Assert.Equal(3, page!.TotalCount);
        Assert.Equal("magnemite", Assert.Single(page.Items).Name);
    }

    [Fact]
    public async Task GetType_ReturnsDamageRelations()
    {
        var type = await _client.GetFromJsonAsync<TypeDetails>("/api/types/electric");

        Assert.Equal(3, type!.PokemonCount);
        Assert.Equal(["water"], type.DoubleDamageTo);
    }

    [Fact]
    public async Task GetEvolutionChain_RemovesRepeatedConditions()
    {
        var chain = await _client.GetFromJsonAsync<EvolutionStage>("/api/pokemon/pikachu/evolution-chain");

        Assert.Equal("pichu", chain!.Name);
        var pikachu = Assert.Single(chain.EvolvesTo);
        Assert.Equal(220, Assert.Single(pikachu.Conditions).MinHappiness);
    }

    [Theory]
    [InlineData("/api/pokemon/missingno", HttpStatusCode.NotFound)]
    [InlineData("/api/abilities/missing", HttpStatusCode.NotFound)]
    [InlineData("/api/pokemon/broken", HttpStatusCode.BadGateway)]
    [InlineData("/api/pokemon?page=0", HttpStatusCode.BadRequest)]
    [InlineData("/api/pokemon?pageSize=101", HttpStatusCode.BadRequest)]
    [InlineData("/api/pokemon?type=a%2Fb", HttpStatusCode.BadRequest)]
    [InlineData("/api/pokemon/pika%3Fchu", HttpStatusCode.BadRequest)]
    [InlineData("/health", HttpStatusCode.OK)]
    [InlineData("/openapi/v1.json", HttpStatusCode.OK)]
    public async Task Endpoint_ReturnsExpectedStatus(string url, HttpStatusCode expected)
    {
        var response = await _client.GetAsync(url);

        Assert.Equal(expected, response.StatusCode);
    }
}
