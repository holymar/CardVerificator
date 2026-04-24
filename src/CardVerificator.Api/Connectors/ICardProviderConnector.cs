using CardVerificator.Api.Models;

namespace CardVerificator.Api.Connectors;

/// <summary>Provides access to the external card provider API.</summary>
public interface ICardProviderConnector
{
    /// <summary>Returns validity dates for the given card number.</summary>
    Task<CardValidityResponse> GetCardValidity(string cardNumber, CancellationToken cancellationToken);

    /// <summary>Returns the current state of the given card number.</summary>
    Task<CardStateResponse> GetCardState(string cardNumber, CancellationToken cancellationToken);
}
