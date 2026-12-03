using System.Net;
using BSUIR_Leuchyshyn.UI.Models;
using BSUIR_Leuchyshyn.UI.Services.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Xunit;

namespace BSUIR_Leuchyshyn.Tests;

public class TokenAccessorTests
{
    [Fact]
    public async Task AnonymousReadsSendClientTokenButWritesDoNot()
    {
        var options = Options.Create(new KeycloakData { ClientSecret = "unit-test-secret" });
        var contexts = new HttpContextAccessor();
        using var keycloak = new HttpClient(new FakeHandler(async request =>
        {
            Assert.EndsWith("/protocol/openid-connect/token", request.RequestUri!.AbsolutePath);
            var body = await request.Content!.ReadAsStringAsync();
            Assert.Contains("grant_type=client_credentials", body);
            Assert.DoesNotContain("scope=kc-admin-api", body);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""{"access_token":"test-access-token"}""", System.Text.Encoding.UTF8, "application/json")
            };
        }));
        var tokens = new KeycloakTokenAccessor(keycloak, contexts, options);
        using var handler = new ApiBearerHandler(tokens, contexts)
        {
            InnerHandler = new FakeHandler(request =>
            {
                if (request.Method == HttpMethod.Get)
                    Assert.Equal("test-access-token", request.Headers.Authorization?.Parameter);
                else
                    Assert.Null(request.Headers.Authorization);
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
            })
        };
        using var api = new HttpClient(handler);
        await api.GetAsync("http://localhost:5002/api/Dishes");
        await api.PostAsync("http://localhost:5002/api/Dishes", null);
    }

    [Fact]
    public async Task AdminTokenRequestsExplicitAdminApiScope()
    {
        var options = Options.Create(new KeycloakData { ClientSecret = "unit-test-secret" });
        using var keycloak = new HttpClient(new FakeHandler(async request =>
        {
            var body = await request.Content!.ReadAsStringAsync();
            Assert.Contains("grant_type=client_credentials", body);
            Assert.Contains("scope=kc-admin-api", body);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""{"access_token":"test-admin-token"}""",
                    System.Text.Encoding.UTF8, "application/json")
            };
        }));
        var tokens = new KeycloakTokenAccessor(keycloak, new HttpContextAccessor(), options);
        Assert.Equal("test-admin-token", await tokens.GetAdminTokenAsync());
    }

    private sealed class FakeHandler(Func<HttpRequestMessage, Task<HttpResponseMessage>> handler) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            handler(request);
    }
}
