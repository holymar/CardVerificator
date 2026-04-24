using System.Text.Json.Serialization;

namespace CardVerificator.Api.Models;

/// <summary>Card validity response from the card provider API.</summary>
public sealed record CardValidityResponse
{
    /// <summary>Date from which the card is valid.</summary>
    [JsonPropertyName("validity_start")]
    public DateTime ValidityStart { get; init; }

    /// <summary>Date until which the card is valid.</summary>
    [JsonPropertyName("validity_end")]
    public DateTime ValidityEnd { get; init; }
}
