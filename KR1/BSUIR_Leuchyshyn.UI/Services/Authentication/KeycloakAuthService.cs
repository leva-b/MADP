using System.Net;
using System.Net.Http.Headers;
using BSUIR_Leuchyshyn.Domain.Models;
using BSUIR_Leuchyshyn.UI.Models;
using Microsoft.Extensions.Options;

namespace BSUIR_Leuchyshyn.UI.Services.Authentication;

public sealed class KeycloakAuthService(HttpClient keycloak, IHttpClientFactory httpClients,
    ITokenAccessor tokens, IOptions<KeycloakData> options) : IAuthService
{
    private readonly KeycloakData _settings = options.Value;

    public async Task<(bool Result, string ErrorMessage)> RegisterUserAsync(string email, string password,
        IFormFile? avatar, CancellationToken cancellationToken = default)
    {
        try
        {
            // Only the backend owns the service account secret.
            var adminToken = await tokens.GetAdminTokenAsync(cancellationToken);
            string? avatarToken = null;
            using var api = httpClients.CreateClient("avatar-api");
            var avatarUrl = new Uri(api.BaseAddress!, "/images/default-avatar.png").AbsoluteUri;
            string? uploaded = null;
            if (avatar is not null)
            {
                avatarToken = await tokens.GetClientTokenAsync(cancellationToken);
                using var multipart = new MultipartFormDataContent();
                var stream = new StreamContent(avatar.OpenReadStream());
                if (MediaTypeHeaderValue.TryParse(avatar.ContentType, out var contentType))
                    stream.Headers.ContentType = contentType;
                multipart.Add(stream, "file", Path.GetFileName(avatar.FileName));
                using var upload = new HttpRequestMessage(HttpMethod.Post, "Avatars") { Content = multipart };
                upload.Headers.Authorization = new AuthenticationHeaderValue("Bearer", avatarToken);
                using var response = await api.SendAsync(upload, cancellationToken);
                var data = response.Content.Headers.ContentType?.MediaType == "application/json"
                    ? await response.Content.ReadFromJsonAsync<ResponseData<string>>(cancellationToken: cancellationToken) : null;
                if (!response.IsSuccessStatusCode || data?.Successfull != true || string.IsNullOrWhiteSpace(data.Data))
                    return (false, data?.ErrorMessage ?? "Не удалось сохранить аватар.");
                avatarUrl = uploaded = data.Data;
            }

            var user = new
            {
                username = email.Trim(),
                email = email.Trim(),
                enabled = true,
                // Local educational realm has no mail service.
                emailVerified = false,
                attributes = new Dictionary<string, string[]> { ["avatar"] = [avatarUrl] },
                credentials = new[] { new { type = "password", temporary = false, value = password } }
            };

            using var request = new HttpRequestMessage(HttpMethod.Post, _settings.UsersEndpoint)
            {
                Content = JsonContent.Create(user)
            };
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);
            using var registered = await keycloak.SendAsync(request, cancellationToken);
            if (registered.IsSuccessStatusCode)
                return (true, string.Empty);

            // Remove an orphan avatar only when Keycloak definitively rejected creation.
            if (uploaded is not null)
            {
                try
                {
                    var name = Path.GetFileName(new Uri(uploaded).AbsolutePath);
                    using var delete = new HttpRequestMessage(HttpMethod.Delete, "Avatars/" + Uri.EscapeDataString(name));
                    delete.Headers.Authorization = new AuthenticationHeaderValue("Bearer", avatarToken);
                    using var _ = await api.SendAsync(delete, cancellationToken);
                }
                catch (HttpRequestException) { }
            }

            return (false, registered.StatusCode == HttpStatusCode.Conflict
                ? "Пользователь с таким email уже существует."
                : $"Регистрация отклонена сервером (HTTP {(int)registered.StatusCode}).");
        }
        catch (HttpRequestException) { return (false, "Сервис регистрации недоступен. Проверьте запуск Keycloak и API."); }
        catch (InvalidOperationException) { return (false, "Проверьте конфигурацию клиента Keycloak."); }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        { return (false, "Сервис регистрации не ответил вовремя."); }
        catch (System.Text.Json.JsonException) { return (false, "Сервис регистрации вернул некорректный ответ."); }
    }
}
