using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Pokedex.Application.Abstractions;
using Pokedex.Infrastructure.PokeApi;

namespace Pokedex.Infrastructure;

public static class DependencyInjection
{
    public const string ReadinessTag = "ready";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<PokeApiOptions>()
            .Bind(configuration.GetSection(PokeApiOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddHybridCache();
        services.AddOptions<HybridCacheOptions>().Configure<IOptions<PokeApiOptions>>((cache, pokeApi) =>
        {
            var duration = TimeSpan.FromMinutes(pokeApi.Value.CacheMinutes);
            cache.DefaultEntryOptions = new HybridCacheEntryOptions
            {
                Expiration = duration,
                LocalCacheExpiration = duration
            };
        });

        services.AddHttpClient<IPokeApiGateway, PokeApiGateway>(ConfigureClient)
            .AddStandardResilienceHandler();

        services.AddHttpClient(PokeApiHealthCheck.ClientName, (provider, client) =>
        {
            ConfigureClient(provider, client);
            client.Timeout = TimeSpan.FromSeconds(5);
        });

        services.AddHealthChecks().AddCheck<PokeApiHealthCheck>("pokeapi", tags: [ReadinessTag]);

        return services;
    }

    private static void ConfigureClient(IServiceProvider provider, HttpClient client)
    {
        var baseUrl = provider.GetRequiredService<IOptions<PokeApiOptions>>().Value.BaseUrl;
        client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
        client.DefaultRequestHeaders.UserAgent.ParseAdd("Pokedex-Api/1.0");
    }
}
