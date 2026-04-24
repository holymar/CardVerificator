using CardVerificator.Api.Connectors;
using CardVerificator.Api.Models;
using CardVerificator.Api.Options;
using CardVerificator.Api.Services;
using CardVerificator.Contracts;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace CardVerificator.Tests.Services;

public class CardServiceTests
{
    private const string CardNumber = "1234567890";
    private static readonly DateTime ValidityEnd = new(2020, 8, 12);

    [Fact]
    public async Task GetCardInfo_CacheHit_DoesNotCallConnector()
    {
        var (sut, cache, connector) = CreateService();
        cache.Set($"cardInfo:{CardNumber}", new CardInfoResponse { ValidityEnd = "12.8.2020", State = "cached" });

        var result = await sut.GetCardInfo(CardNumber, CancellationToken.None);

        Assert.Equal("cached", result.State);
        connector.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetCardInfo_CacheMiss_CallsBothConnectorMethods()
    {
        var (sut, _, connector) = CreateService();

        await sut.GetCardInfo(CardNumber, CancellationToken.None);

        connector.Verify(c => c.GetCardValidity(CardNumber, It.IsAny<CancellationToken>()), Times.Once);
        connector.Verify(c => c.GetCardState(CardNumber, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetCardInfo_ValidResponse_FormatsDateCorrectly()
    {
        var (sut, _, _) = CreateService();

        var result = await sut.GetCardInfo(CardNumber, CancellationToken.None);

        Assert.Equal("12.8.2020", result.ValidityEnd);
    }

    [Fact]
    public async Task GetCardInfo_CacheMiss_PopulatesCache()
    {
        var (sut, cache, _) = CreateService();

        await sut.GetCardInfo(CardNumber, CancellationToken.None);

        Assert.True(cache.TryGetValue($"cardInfo:{CardNumber}", out _));
    }

    private static (CardService Service, IMemoryCache Cache, Mock<ICardProviderConnector> Connector) CreateService()
    {
        var connector = new Mock<ICardProviderConnector>();
        connector.Setup(c => c.GetCardValidity(CardNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CardValidityResponse { ValidityEnd = ValidityEnd });
        connector.Setup(c => c.GetCardState(CardNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CardStateResponse { StateDescription = "Aktivní v držení klienta" });

        var cache = new MemoryCache(new MemoryCacheOptions());
        var options = Options.Create(new CacheOptions { CardInfoExpirationMinutes = 5 });

        return (new CardService(connector.Object, cache, options), cache, connector);
    }
}
