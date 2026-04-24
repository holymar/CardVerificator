using System.Globalization;
using CardVerificator.Api.Connectors;
using CardVerificator.Api.Options;
using CardVerificator.Contracts;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace CardVerificator.Api.Services;

/// <summary>Retrieves card validity and state from the card provider API.</summary>
public class CardService
{
    private readonly ICardProviderConnector _connector;
    private readonly IMemoryCache _cache;
    private readonly TimeSpan _cacheExpiration;

    /// <summary>Initializes a new instance of <see cref="CardService"/>.</summary>
    public CardService(ICardProviderConnector connector, IMemoryCache cache, IOptions<CacheOptions> cacheOptions)
    {
        _connector = connector;
        _cache = cache;
        _cacheExpiration = TimeSpan.FromMinutes(cacheOptions.Value.CardInfoExpirationMinutes);
    }

    /// <summary>Returns validity and state for the given card number, using cache when available.</summary>
    /// <param name="cardNumber">Card number to look up.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    public async Task<CardInfoResponse> GetCardInfo(string cardNumber, CancellationToken cancellationToken)
    {
        var cacheKey = $"cardInfo:{cardNumber}";
        if (_cache.TryGetValue(cacheKey, out CardInfoResponse? cached))
            return cached!;

        var validityTask = _connector.GetCardValidity(cardNumber, cancellationToken);
        var stateTask = _connector.GetCardState(cardNumber, cancellationToken);

        await Task.WhenAll(validityTask, stateTask);

        var validity = await validityTask;
        var state = await stateTask;
        var result = new CardInfoResponse
        {
            ValidityEnd = validity.ValidityEnd.ToString("d.M.yyyy", CultureInfo.InvariantCulture),
            State = state.StateDescription
        };

        _cache.Set(cacheKey, result, _cacheExpiration);

        return result;
    }
}
