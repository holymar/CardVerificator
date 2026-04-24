using CardVerificator.Api.Models;
using System.Net.Http.Json;

namespace CardVerificator.Api.Connectors;

/// <summary>HTTP connector for the external card provider API.</summary>
public class CardProviderConnector : ICardProviderConnector
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<CardProviderConnector> _logger;

    /// <summary>Initializes a new instance of <see cref="CardProviderConnector"/>.</summary>
    public CardProviderConnector(HttpClient httpClient, ILogger<CardProviderConnector> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    /// <inheritdoc/>
    public async Task<CardValidityResponse> GetCardValidity(string cardNumber, CancellationToken cancellationToken)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<CardValidityResponse>($"cards/{cardNumber}/validity", cancellationToken)
                ?? throw new InvalidOperationException("Card provider API returned null for card validity");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve validity for card {CardNumber}", Mask(cardNumber));
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<CardStateResponse> GetCardState(string cardNumber, CancellationToken cancellationToken)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<CardStateResponse>($"cards/{cardNumber}/state", cancellationToken)
                ?? throw new InvalidOperationException("Card provider API returned null for card state");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve state for card {CardNumber}", Mask(cardNumber));
            throw;
        }
    }

    private static string Mask(string cardNumber) =>
        cardNumber.Length <= 4 ? "****" : $"****{cardNumber[^4..]}";
}
