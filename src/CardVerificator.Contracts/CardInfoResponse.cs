namespace CardVerificator.Contracts;

/// <summary>Response containing card validity and state information.</summary>
public sealed record CardInfoResponse
{
    /// <summary>Card expiry date formatted as d.M.yyyy (e.g. "12.8.2020").</summary>
    public string ValidityEnd { get; init; } = string.Empty;

    /// <summary>Human-readable card state (e.g. "Aktivní v držení klienta").</summary>
    public string State { get; init; } = string.Empty;
}
