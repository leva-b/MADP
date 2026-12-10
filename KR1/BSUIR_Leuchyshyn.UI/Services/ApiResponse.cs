using System.Text.Json;
using BSUIR_Leuchyshyn.Domain.Models;

namespace BSUIR_Leuchyshyn.UI.Services;

internal static class ApiResponse
{
    public static async Task<ResponseData<T>> SendAsync<T>(HttpClient client, HttpRequestMessage request)
    {
        try
        {
            using (request)
            using (var response = await client.SendAsync(request))
            {
                if (response.Content.Headers.ContentType?.MediaType == "application/json")
                {
                    var content = await response.Content.ReadFromJsonAsync<ResponseData<T>>();
                    if (content is not null && (response.IsSuccessStatusCode || !content.Successfull))
                        return content;
                }
                return ResponseData<T>.Error($"Ошибка API (HTTP {(int)response.StatusCode}).");
            }
        }
        catch (HttpRequestException)
        {
            return ResponseData<T>.Error("API недоступен. Запустите проект BSUIR_Leuchyshyn.API.");
        }
        catch (TaskCanceledException)
        {
            return ResponseData<T>.Error("Сервис API не ответил вовремя.");
        }
        catch (JsonException)
        {
            return ResponseData<T>.Error("Не удалось обработать ответ API.");
        }
    }
}
