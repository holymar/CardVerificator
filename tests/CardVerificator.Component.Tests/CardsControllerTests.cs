using CardVerificator.Component.Tests.Utils;
using CardVerificator.Contracts;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Xunit;

namespace CardVerificator.Component.Tests;

public class CardsControllerTests : IClassFixture<TestApplicationFactory>
{
    private const string Route = "cards";
    private const string ValidCardNumber = "1234567890";

    private readonly HttpClient _httpClient;

    public CardsControllerTests(TestApplicationFactory factory)
    {
        _httpClient = factory.CreateClient();
        SetBasicAuth("test-user", "test-password");
    }

    [Fact]
    public async Task GetCardInfo_ValidCardNumber_Returns200()
    {
        var result = await _httpClient.GetFromJsonAsync<CardInfoResponse>($"{Route}/{ValidCardNumber}");

        Assert.NotNull(result);
        Assert.Equal("12.8.2020", result.ValidityEnd);
        Assert.Equal("Aktivní v držení klienta", result.State);
    }

    [Fact]
    public async Task GetCardInfo_LettersInNumber_Returns400()
    {
        var response = await _httpClient.GetAsync($"{Route}/ABC12345");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetCardInfo_TooShortNumber_Returns400()
    {
        var response = await _httpClient.GetAsync($"{Route}/1234567");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetCardInfo_MissingAuth_Returns401()
    {
        _httpClient.DefaultRequestHeaders.Authorization = null;

        var response = await _httpClient.GetAsync($"{Route}/{ValidCardNumber}");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetCardInfo_WrongCredentials_Returns401()
    {
        SetBasicAuth("test-user", "wrong-password");

        var response = await _httpClient.GetAsync($"{Route}/{ValidCardNumber}");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private void SetBasicAuth(string username, string password)
    {
        var encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}"));
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Basic", encoded);
    }
}
