using System.Net.Http.Headers;

namespace BSUIR_Leuchyshyn.UI.Services.Authentication;

// Header belongs to the individual request, not to a shared HttpClient.
public sealed class ApiBearerHandler(ITokenAccessor tokens, IHttpContextAccessor contexts) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (request.Headers.Authorization is null)
        {
            string? token = null;
            var context = contexts.HttpContext;
            if (context?.User.Identity?.IsAuthenticated == true)
            {
                token = await tokens.GetAccessTokenAsync(cancellationToken);
            }
            else if (request.Method == HttpMethod.Get)
            {
                // Reads are public; unavailable Keycloak must not break catalog browsing.
                try
                {
                    token = await tokens.GetClientTokenAsync(cancellationToken);
                }
                catch (HttpRequestException) { }
                catch (InvalidOperationException) { }
                catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested) { }
            }

            if (!string.IsNullOrWhiteSpace(token))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
