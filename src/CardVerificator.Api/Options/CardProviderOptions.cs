using System.ComponentModel.DataAnnotations;

namespace CardVerificator.Api.Options;

/// <summary>Configuration for the external card provider API.</summary>
public sealed record CardProviderOptions
{
    /// <summary>Base URL of the card provider API.</summary>
    [Required]
    public string BaseUrl { get; init; } = string.Empty;
}
