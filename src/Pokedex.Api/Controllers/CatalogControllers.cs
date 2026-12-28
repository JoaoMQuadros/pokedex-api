using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Pokedex.Application.Abstractions;
using Pokedex.Application.Contracts;

namespace Pokedex.Api.Controllers;

// These endpoints have no business rule, so they use the gateway directly
// instead of going through a service that would only forward the call.

[ApiController]
[Route("api/abilities")]
[Produces("application/json")]
public sealed class AbilitiesController(IPokeApiGateway gateway) : ControllerBase
{
    /// <summary>Gets an ability and the Pokémon that can have it.</summary>
    [HttpGet("{idOrName}")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<AbilityDetails> Get(
        [RegularExpression(RouteRules.ResourceKey)] string idOrName, CancellationToken cancellationToken) =>
        gateway.GetAbilityAsync(idOrName.ToLowerInvariant(), cancellationToken);
}

[ApiController]
[Route("api/types")]
[Produces("application/json")]
public sealed class TypesController(IPokeApiGateway gateway) : ControllerBase
{
    /// <summary>Lists all types.</summary>
    [HttpGet]
    public Task<IReadOnlyList<TypeSummary>> GetAll(CancellationToken cancellationToken) =>
        gateway.GetTypesAsync(cancellationToken);

    /// <summary>Gets a type and its damage relations.</summary>
    [HttpGet("{idOrName}")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<TypeDetails> Get(
        [RegularExpression(RouteRules.ResourceKey)] string idOrName, CancellationToken cancellationToken)
    {
        var type = await gateway.GetTypeAsync(idOrName.ToLowerInvariant(), cancellationToken);
        return type.Details;
    }
}
