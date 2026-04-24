using CardVerificator.Api.Connectors;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Http;

namespace CardVerificator.Component.Tests.Utils;

public class TestApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Test");

        builder.ConfigureAppConfiguration(config =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Auth:UserName"] = "test-user",
                ["Auth:Password"] = "test-password",
                ["CardProvider:BaseUrl"] = "http://fake-card-provider/",
                ["Cache:CardInfoExpirationMinutes"] = "1"
            });
        });

        builder.ConfigureTestServices(services =>
        {
            services.Configure<HttpClientFactoryOptions>(
                typeof(CardProviderConnector).Name,
                options =>
                {
                    options.HttpMessageHandlerBuilderActions.Clear();
                    options.HttpMessageHandlerBuilderActions.Add(b =>
                        b.PrimaryHandler = new FakeCardProviderHandler());
                });
        });
    }
}
