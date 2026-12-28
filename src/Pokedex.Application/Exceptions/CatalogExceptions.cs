namespace Pokedex.Application.Exceptions;

public sealed class ResourceNotFoundException(string resource, string key)
    : Exception($"{resource} '{key}' was not found.");

public sealed class ExternalServiceException(string message, bool isTimeout = false, Exception? innerException = null)
    : Exception(message, innerException)
{
    public bool IsTimeout { get; } = isTimeout;
}
