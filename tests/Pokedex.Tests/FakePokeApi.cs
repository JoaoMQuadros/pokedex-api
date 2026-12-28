using System.Collections.Concurrent;
using System.Net;
using System.Text;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace Pokedex.Tests;

/// <summary>Stands in for PokéAPI, so tests are fast and do not depend on the network.</summary>
public sealed class FakePokeApi : HttpMessageHandler
{
    public ConcurrentQueue<string> Requests { get; } = new();

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var path = request.RequestUri!.PathAndQuery.Replace("/api/v2/", string.Empty);
        Requests.Enqueue(path);

        var (status, body) = path switch
        {
            "pokemon/pikachu" => (HttpStatusCode.OK, Payloads.Pikachu),
            "pokemon?offset=2&limit=2" => (HttpStatusCode.OK, Payloads.SecondPage),
            "type/electric" => (HttpStatusCode.OK, Payloads.ElectricType),
            "pokemon-species/25" => (HttpStatusCode.OK, Payloads.PikachuSpecies),
            "evolution-chain/10" => (HttpStatusCode.OK, Payloads.EvolutionChain),
            // 403 is not transient, so the resilience handler does not retry it.
            "pokemon/broken" => (HttpStatusCode.Forbidden, "{}"),
            _ => (HttpStatusCode.NotFound, "Not Found")
        };

        return Task.FromResult(new HttpResponseMessage(status)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json")
        });
    }
}

public sealed class ApiFactory : WebApplicationFactory<Program>
{
    public FakePokeApi PokeApi { get; } = new();

    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder) =>
        builder.ConfigureTestServices(services => services.ConfigureHttpClientDefaults(
            client => client.ConfigurePrimaryHttpMessageHandler(() => PokeApi)));
}
