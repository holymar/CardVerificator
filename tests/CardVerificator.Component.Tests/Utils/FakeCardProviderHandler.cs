using System.Net;
using System.Text;

namespace CardVerificator.Component.Tests.Utils;

public class FakeCardProviderHandler : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var path = request.RequestUri!.ToString();

        var json = path.Contains("validity")
            ? """{"validity_start":"2016-08-12T00:00:00","validity_end":"2020-08-12T00:00:00"}"""
            : """{"state_id":100,"state_description":"Aktivní v držení klienta"}""";

        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        });
    }
}
