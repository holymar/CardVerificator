using System.ComponentModel.DataAnnotations;

namespace CardVerificator.Api.Options;

/// <summary>Options for the in-memory card info cache.</summary>
public sealed record CacheOptions
{
    /// <summary>How long a cached card info entry is kept, in minutes.</summary>
    [Range(1, 1440)]
    public int CardInfoExpirationMinutes { get; init; } = 5;
}
