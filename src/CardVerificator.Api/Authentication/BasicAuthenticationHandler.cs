using CardVerificator.Api.Options;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;

namespace CardVerificator.Api.Authentication;

/// <summary>Handles HTTP Basic authentication using credentials from configuration.</summary>
public class BasicAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private readonly AuthOptions _auth;

    /// <summary>Initializes a new instance of <see cref="BasicAuthenticationHandler"/>.</summary>
    public BasicAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IOptions<AuthOptions> authOptions)
        : base(options, logger, encoder)
    {
        _auth = authOptions.Value;
    }

    /// <inheritdoc/>
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue("Authorization", out var value))
            return Task.FromResult(AuthenticateResult.Fail("Missing Authorization header"));

        var header = value.ToString();
        if (!header.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
            return Task.FromResult(AuthenticateResult.Fail("Authorization header must start with 'Basic'"));

        string decoded;
        try
        {
            decoded = Encoding.UTF8.GetString(
                Convert.FromBase64String(header["Basic ".Length..]));
        }
        catch (FormatException)
        {
            return Task.FromResult(AuthenticateResult.Fail("Invalid Base64 in Authorization header"));
        }

        var separatorIndex = decoded.IndexOf(':');
        if (separatorIndex < 0)
            return Task.FromResult(AuthenticateResult.Fail("Invalid Authorization header format"));

        var userName = decoded[..separatorIndex];
        var password = decoded[(separatorIndex + 1)..];

        var userNameMatch = CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(userName), Encoding.UTF8.GetBytes(_auth.UserName));
        var passwordMatch = CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(password), Encoding.UTF8.GetBytes(_auth.Password));

        if (!userNameMatch || !passwordMatch)
            return Task.FromResult(AuthenticateResult.Fail("Invalid username or password"));

        var claimsPrincipal = new ClaimsPrincipal(
            new ClaimsIdentity(
                new BasicAuthenticationIdentity(userName),
                [new Claim(ClaimTypes.Name, userName)]));

        return Task.FromResult(AuthenticateResult.Success(
            new AuthenticationTicket(claimsPrincipal, Scheme.Name)));
    }
}
