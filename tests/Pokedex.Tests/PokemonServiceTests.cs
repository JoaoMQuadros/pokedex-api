using Pokedex.Application.Abstractions;
using Pokedex.Application.Contracts;
using Pokedex.Application.Services;

namespace Pokedex.Tests;

public sealed class PokemonServiceTests
{
    private readonly StubGateway _gateway = new();

    [Fact]
    public async Task GetPage_WithType_NormalizesNameAndSlicesResults()
    {
        var service = new PokemonService(_gateway);

        var page = await service.GetPageAsync(2, 2, "  FIRE ", CancellationToken.None);

        Assert.Equal("fire", _gateway.RequestedType);
        Assert.Equal(3, page.TotalCount);
        Assert.Equal([3], page.Items.Select(item => item.Id));
    }

    [Fact]
    public async Task GetPage_BeyondLastPage_ReturnsNoItems()
    {
        var service = new PokemonService(_gateway);

        var page = await service.GetPageAsync(10, 20, "fire", CancellationToken.None);

        Assert.Empty(page.Items);
    }

    private sealed class StubGateway : IPokeApiGateway
    {
        public string? RequestedType { get; private set; }

        public Task<TypeRecord> GetTypeAsync(string idOrName, CancellationToken cancellationToken)
        {
            RequestedType = idOrName;
            PokemonSummary[] pokemon = [new(1, "one"), new(2, "two"), new(3, "three")];
            var details = new TypeDetails(10, "fire", pokemon.Length, [], [], [], [], [], []);
            return Task.FromResult(new TypeRecord(details, pokemon));
        }

        public Task<PagedSlice> GetPokemonSliceAsync(int offset, int limit, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<PokemonRecord> GetPokemonAsync(string idOrName, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<IReadOnlyList<TypeSummary>> GetTypesAsync(CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<AbilityDetails> GetAbilityAsync(string idOrName, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<EvolutionStage> GetEvolutionChainAsync(int speciesId, CancellationToken cancellationToken) =>
            throw new NotSupportedException();
    }
}
