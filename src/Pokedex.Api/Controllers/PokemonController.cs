using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Pokedex.Application.Contracts;
using Pokedex.Application.Services;

namespace Pokedex.Api.Controllers;

[ApiController]
[Route("api/pokemon")]
[Produces("application/json")]
public sealed class PokemonController(PokemonService service) : ControllerBase
{
    /// <summary>Lists Pokémon, optionally filtered by type.</summary>
    [HttpGet]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public Task<PagedResponse<PokemonSummary>> GetPage(
        [FromQuery, Range(1, 10_000)] int page = 1,
        [FromQuery, Range(1, 100)] int pageSize = 20,
        [FromQuery, RegularExpression(RouteRules.ResourceKey)] string? type = null,
        CancellationToken cancellationToken = default) =>
        service.GetPageAsync(page, pageSize, type, cancellationToken);

    /// <summary>Gets a Pokémon by numeric ID or by name.</summary>
    [HttpGet("{idOrName}")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<PokemonDetails> Get(
        [RegularExpression(RouteRules.ResourceKey)] string idOrName, CancellationToken cancellationToken) =>
        service.GetAsync(idOrName, cancellationToken);

    /// <summary>Gets the base stats of a Pokémon and their total.</summary>
    [HttpGet("{idOrName}/stats")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<PokemonStatsResponse> GetStats(
        [RegularExpression(RouteRules.ResourceKey)] string idOrName, CancellationToken cancellationToken) =>
        service.GetStatsAsync(idOrName, cancellationToken);

    /// <summary>Gets the whole evolution chain the Pokémon belongs to.</summary>
    [HttpGet("{idOrName}/evolution-chain")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<EvolutionStage> GetEvolutionChain(
        [RegularExpression(RouteRules.ResourceKey)] string idOrName, CancellationToken cancellationToken) =>
        service.GetEvolutionChainAsync(idOrName, cancellationToken);
}
