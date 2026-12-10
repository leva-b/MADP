using System.Globalization;
using System.Text.Json;
using BSUIR_Leuchyshyn.Domain.Entities;
using BSUIR_Leuchyshyn.Domain.Models;
using Microsoft.AspNetCore.Http;

namespace BSUIR_Leuchyshyn.Blazor.Services;

public sealed class DataService : IDataService
{
    private readonly HttpClient _client;
    private readonly int _pageSize;

    public DataService(HttpClient client, IConfiguration configuration)
    {
        _client = client;
        _pageSize = configuration.GetValue<int>("PageSize");
        if (_pageSize <= 0)
            throw new InvalidOperationException("Укажите положительный PageSize в appsettings.json.");
    }

    public event Action? DataLoaded;
    public List<Category> Categories { get; private set; } = new();
    public List<Dish> Dishes { get; private set; } = new();
    public bool Success { get; private set; } = true;
    public string? ErrorMessage { get; private set; }
    public bool IsLoading { get; private set; }
    public int TotalPages { get; private set; } = 1;
    public int CurrentPage { get; set; } = 1;
    public Category? SelectedCategory { get; set; }

    public Task GetCategoryListAsync() => LoadAsync(async () =>
    {
        Categories = new();
        Dishes = new();
        var categories = await GetAsync<List<Category>>("Categories");
        Categories = categories;
        SelectedCategory = categories.FirstOrDefault(category => category.Id == SelectedCategory?.Id);
    });

    public Task GetProductListAsync() => LoadAsync(async () =>
    {
        Dishes = new();
        var route = "Dishes";
        if (SelectedCategory is not null)
            route += "/" + Uri.EscapeDataString(SelectedCategory.NormalizedName);

        var query = QueryString.Create(new[]
        {
            KeyValuePair.Create<string, string?>("pageNo", CurrentPage.ToString(CultureInfo.InvariantCulture)),
            KeyValuePair.Create<string, string?>("pageSize", _pageSize.ToString(CultureInfo.InvariantCulture))
        });

        var page = await GetAsync<ListModel<Dish>>(route + query);
        Dishes = page.Items;
        CurrentPage = page.CurrentPage;
        TotalPages = page.TotalPages;
    });

    private async Task<T> GetAsync<T>(string route) where T : class
    {
        using var response = await _client.GetAsync(route);
        var result = await response.Content.ReadFromJsonAsync<ResponseData<T>>();
        if (!response.IsSuccessStatusCode || result is not { Successfull: true, Data: not null })
            throw new CatalogApiException(result?.ErrorMessage ?? $"API вернул ошибку (HTTP {(int)response.StatusCode}).");

        return result.Data;
    }

    private async Task LoadAsync(Func<Task> load)
    {
        if (IsLoading)
            return;

        IsLoading = true;
        Success = true;
        ErrorMessage = null;
        DataLoaded?.Invoke();
        try
        {
            await load();
        }
        catch (CatalogApiException exception)
        {
            Fail(exception.Message);
        }
        catch (HttpRequestException)
        {
            Fail("Сервер API недоступен. Убедитесь, что он запущен.");
        }
        catch (OperationCanceledException)
        {
            Fail("Сервер API не ответил вовремя.");
        }
        catch (JsonException)
        {
            Fail("Сервер API вернул некорректные данные.");
        }
        catch (NotSupportedException)
        {
            Fail("Сервер API вернул неподдерживаемый ответ.");
        }
        finally
        {
            IsLoading = false;
            DataLoaded?.Invoke();
        }
    }

    private void Fail(string message)
    {
        Success = false;
        ErrorMessage = message;
        Dishes = new();
    }

    private sealed class CatalogApiException(string message) : Exception(message);
}
