using System.Net;
using System.Text;
using CardVerificator.Api.Connectors;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CardVerificator.Tests.Connectors;

public class CardProviderConnectorTests
{
    private const string CardNumber = "1234567890";

    [Fact]
    public async Task GetCardValidity_Success_ReturnsDeserializedResponse()
    {
        var connector = CreateConnector(HttpStatusCode.OK,
            """{"validity_start":"2016-08-12T00:00:00","validity_end":"2020-08-12T00:00:00"}""");

        var result = await connector.GetCardValidity(CardNumber, CancellationToken.None);

        Assert.Equal(new DateTime(2020, 8, 12), result.ValidityEnd);
    }

    [Fact]
    public async Task GetCardValidity_NullJsonResponse_ThrowsInvalidOperationException()
    {
        var connector = CreateConnector(HttpStatusCode.OK, "null");

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => connector.GetCardValidity(CardNumber, CancellationToken.None));
    }

    [Fact]
    public async Task GetCardValidity_HttpError_RethrowsException()
    {
        var connector = CreateConnector(HttpStatusCode.InternalServerError);

        await Assert.ThrowsAsync<HttpRequestException>(
            () => connector.GetCardValidity(CardNumber, CancellationToken.None));
    }

    [Fact]
    public async Task GetCardState_Success_ReturnsDeserializedResponse()
    {
        var connector = CreateConnector(HttpStatusCode.OK,
            """{"state_id":100,"state_description":"Aktivní v držení klienta"}""");

        var result = await connector.GetCardState(CardNumber, CancellationToken.None);

        Assert.Equal(100, result.StateId);
        Assert.Equal("Aktivní v držení klienta", result.StateDescription);
    }

    [Fact]
    public async Task GetCardState_NullJsonResponse_ThrowsInvalidOperationException()
    {
        var connector = CreateConnector(HttpStatusCode.OK, "null");

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => connector.GetCardState(CardNumber, CancellationToken.None));
    }

    [Fact]
    public async Task GetCardState_HttpError_RethrowsException()
    {
        var connector = CreateConnector(HttpStatusCode.ServiceUnavailable);

        await Assert.ThrowsAsync<HttpRequestException>(
            () => connector.GetCardState(CardNumber, CancellationToken.None));
    }

    private static CardProviderConnector CreateConnector(HttpStatusCode statusCode, string? jsonContent = null)
    {
        var handler = new StubHttpMessageHandler(statusCode, jsonContent);
        var client = new HttpClient(handler) { BaseAddress = new Uri("http://test/") };
        return new CardProviderConnector(client, NullLogger<CardProviderConnector>.Instance);
    }

    private sealed class StubHttpMessageHandler(HttpStatusCode statusCode, string? content) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var response = new HttpResponseMessage(statusCode);
            if (content is not null)
                response.Content = new StringContent(content, Encoding.UTF8, "application/json");
            return Task.FromResult(response);
        }
    }
}
