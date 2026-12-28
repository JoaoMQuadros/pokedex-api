using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Pokedex.Infrastructure.PokeApi;

/// <summary>Checks the dependency directly, without cache.</summary>
public sealed class PokeApiHealthCheck(IHttpClientFactory httpClientFactory) : IHealthCheck
{
    public const string ClientName = "pokeapi-health";

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            var client = httpClientFactory.CreateClient(ClientName);
            using var response = await client.GetAsync("type?limit=1", cancellationToken);

            return response.IsSuccessStatusCode
                ? HealthCheckResult.Healthy()
                : HealthCheckResult.Unhealthy($"PokéAPI answered {(int)response.StatusCode}.");
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            return HealthCheckResult.Unhealthy("PokéAPI is unreachable.", exception);
        }
    }
}
