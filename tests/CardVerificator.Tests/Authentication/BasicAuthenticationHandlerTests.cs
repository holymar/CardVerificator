using System.Text;
using System.Text.Encodings.Web;
using CardVerificator.Api.Authentication;
using CardVerificator.Api.Options;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace CardVerificator.Tests.Authentication;

public class BasicAuthenticationHandlerTests
{
    private static readonly AuthOptions ValidAuth = new() { UserName = "user", Password = "pass" };

    [Fact]
    public async Task AuthenticateAsync_ValidCredentials_Succeeds()
    {
        var result = await AuthenticateAsync(BasicHeader("user", "pass"));

        Assert.True(result.Succeeded);
        Assert.Equal("user", result.Principal!.Identity!.Name);
    }

    [Fact]
    public async Task AuthenticateAsync_MissingHeader_Fails()
    {
        var result = await AuthenticateAsync(authHeader: null);

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task AuthenticateAsync_NonBasicScheme_Fails()
    {
        var result = await AuthenticateAsync("Bearer some-token");

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task AuthenticateAsync_InvalidBase64_Fails()
    {
        var result = await AuthenticateAsync("Basic not-valid-base64!!!");

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task AuthenticateAsync_NoColonSeparator_Fails()
    {
        var encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes("nocolon"));
        var result = await AuthenticateAsync($"Basic {encoded}");

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task AuthenticateAsync_WrongPassword_Fails()
    {
        var result = await AuthenticateAsync(BasicHeader("user", "wrong"));

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task AuthenticateAsync_WrongUsername_Fails()
    {
        var result = await AuthenticateAsync(BasicHeader("attacker", "pass"));

        Assert.False(result.Succeeded);
    }

    private static string BasicHeader(string username, string password) =>
        $"Basic {Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}"))}";

    private static async Task<AuthenticateResult> AuthenticateAsync(string? authHeader)
    {
        var optionsMonitor = new Mock<IOptionsMonitor<AuthenticationSchemeOptions>>();
        optionsMonitor.Setup(m => m.Get(It.IsAny<string?>())).Returns(new AuthenticationSchemeOptions());

        var handler = new BasicAuthenticationHandler(
            optionsMonitor.Object,
            new NullLoggerFactory(),
            UrlEncoder.Default,
            Options.Create(ValidAuth));

        var context = new DefaultHttpContext();
        if (authHeader is not null)
            context.Request.Headers.Authorization = authHeader;

        var scheme = new AuthenticationScheme("Basic", null, typeof(BasicAuthenticationHandler));
        await handler.InitializeAsync(scheme, context);

        return await handler.AuthenticateAsync();
    }
}
