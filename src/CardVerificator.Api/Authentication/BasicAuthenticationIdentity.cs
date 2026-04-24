using System.Security.Principal;

namespace CardVerificator.Api.Authentication;

/// <summary>Represents the identity of a Basic-authenticated user.</summary>
public sealed record BasicAuthenticationIdentity(string? Name) : IIdentity
{
    /// <inheritdoc/>
    public string? AuthenticationType => "Basic";

    /// <inheritdoc/>
    public bool IsAuthenticated => true;
}
