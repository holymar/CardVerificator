using System.ComponentModel.DataAnnotations;

namespace CardVerificator.Api.Options;

/// <summary>Credentials for HTTP Basic authentication.</summary>
public sealed record AuthOptions
{
    /// <summary>Expected username.</summary>
    [Required]
    public string UserName { get; init; } = string.Empty;

    /// <summary>Expected password.</summary>
    [Required]
    public string Password { get; init; } = string.Empty;
}
