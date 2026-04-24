using CardVerificator.Component.Tests.Utils;
using System.Net;
using Xunit;

namespace CardVerificator.Component.Tests;

public class HealthCheckTests(TestApplicationFactory factory) : IClassFixture<TestApplicationFactory>
{
    [Fact]
    public async Task HealthCheck_NoAuth_Returns200()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("healthz");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
