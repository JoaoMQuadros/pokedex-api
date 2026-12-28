namespace Pokedex.Api.Controllers;

internal static class RouteRules
{
    // Numeric IDs or names such as "mr-mime". Blocks anything that could change the external URL.
    public const string ResourceKey = "^[a-zA-Z0-9-]{1,60}$";
}
