using Microsoft.Extensions.DependencyInjection;
using Pokedex.Application.Services;

namespace Pokedex.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services) =>
        services.AddScoped<PokemonService>();
}
