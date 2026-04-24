using System.Text.Json.Serialization;

namespace CardVerificator.Api.Models;

/// <summary>Card state response from the card provider API.</summary>
public sealed record CardStateResponse
{
    /// <summary>Numeric state identifier.</summary>
    [JsonPropertyName("state_id")]
    public int StateId { get; init; }

    /// <summary>Human-readable state description.</summary>
    [JsonPropertyName("state_description")]
    public string StateDescription { get; init; } = string.Empty;
}
