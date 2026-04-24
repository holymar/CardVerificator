using System.ComponentModel.DataAnnotations;

namespace CardVerificator.Contracts;

/// <summary>Request parameters for card info lookup.</summary>
public sealed record CardInfoRequest
{
    /// <summary>Card number to look up. Must be 8–20 digits.</summary>
    [Required]
    [StringLength(20, MinimumLength = 8, ErrorMessage = "Card number must be between 8 and 20 characters.")]
    public string CardNumber { get; init; } = string.Empty;
}
