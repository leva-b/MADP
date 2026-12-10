using System.Net;
using System.Net.Http.Json;
using BSUIR_Leuchyshyn.Blazor.Services;
using BSUIR_Leuchyshyn.Domain.Entities;
using BSUIR_Leuchyshyn.Domain.Models;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace BSUIR_Leuchyshyn.Blazor.Tests;

public class DataServiceTests
{
    [Fact]
    public async Task LoadsCategoriesAndNotifiesSubscribers()
    {
        var category = new Category { Id = 1, Name = "Салаты", NormalizedName = "salads" };
        using var http = Client(request =>
        {
            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.Equal("/api/Categories", request.RequestUri!.AbsolutePath);
            return Json(ResponseData<List<Category>>.Success([category]));
        });
        var service = Create(http);
        var states = new List<bool>();
        service.DataLoaded += () => states.Add(service.IsLoading);

        await service.GetCategoryListAsync();

        Assert.True(service.Success);
        Assert.Equal("salads", Assert.Single(service.Categories).NormalizedName);
        Assert.Equal(new[] { true, false }, states);
    }

    [Fact]
    public async Task UsesSelectedCategoryPageAndConfiguredPageSize()
    {
        using var http = Client(request =>
        {
            Assert.Equal("/api/Dishes/main-dishes?pageNo=2&pageSize=2", request.RequestUri!.PathAndQuery);
            return Json(Page(2, 4, new Dish { Id = 8, Name = "Рыба", Price = 12.50m }));
        });
        var service = Create(http, 2);
        service.SelectedCategory = new Category { NormalizedName = "main-dishes" };
        service.CurrentPage = 2;

        await service.GetProductListAsync();

        Assert.True(service.Success);
        Assert.Equal(2, service.CurrentPage);
        Assert.Equal(4, service.TotalPages);
        Assert.Equal(8, Assert.Single(service.Dishes).Id);
    }

    [Fact]
    public async Task AllCategoriesUsesUnfilteredRouteAndAcceptsEmptyPage()
    {
        using var http = Client(request =>
        {
            Assert.Equal("/api/Dishes?pageNo=1&pageSize=3", request.RequestUri!.PathAndQuery);
            return Json(Page(1, 1));
        });
        var service = Create(http);

        await service.GetProductListAsync();

        Assert.True(service.Success);
        Assert.Equal(1, service.TotalPages);
        Assert.Empty(service.Dishes);
    }

    [Fact]
    public async Task ApiErrorClearsOldDishesAndPreservesMessage()
    {
        var count = 0;
        using var http = Client(_ => ++count == 1
            ? Json(Page(1, 2, new Dish { Id = 1, Name = "Суп" }))
            : Json(ResponseData<ListModel<Dish>>.Error("Такой страницы не существует."), HttpStatusCode.BadRequest));
        var service = Create(http);
        await service.GetProductListAsync();
        Assert.Single(service.Dishes);

        service.CurrentPage = 2;
        await service.GetProductListAsync();

        Assert.False(service.Success);
        Assert.Equal("Такой страницы не существует.", service.ErrorMessage);
        Assert.Empty(service.Dishes);
        Assert.False(service.IsLoading);
    }

    [Fact]
    public async Task UnreachableApiReportsErrorAndCanRetry()
    {
        var count = 0;
        using var http = Client(_ => ++count == 1
            ? throw new HttpRequestException("Connection refused")
            : Json(Page(1, 1, new Dish { Id = 1 })));
        var service = Create(http);

        await service.GetProductListAsync();
        Assert.False(service.Success);
        Assert.Contains("недоступен", service.ErrorMessage);

        await service.GetProductListAsync();
        Assert.True(service.Success);
        Assert.Null(service.ErrorMessage);
        Assert.Single(service.Dishes);
    }

    [Fact]
    public async Task InvalidJsonDoesNotCrashCatalog()
    {
        using var http = Client(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("not json")
        });
        var service = Create(http);

        await service.GetCategoryListAsync();

        Assert.False(service.Success);
        Assert.Contains("некорректные данные", service.ErrorMessage);
        Assert.Empty(service.Categories);
        Assert.False(service.IsLoading);
    }

    [Fact]
    public async Task ConcurrentRequestsDoNotReplaceSharedState()
    {
        var completion = new TaskCompletionSource<HttpResponseMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
        var requests = 0;
        using var http = new HttpClient(new Handler(_ =>
        {
            requests++;
            return completion.Task;
        })) { BaseAddress = new Uri("http://localhost:5002/api/") };
        var service = Create(http);
        var first = service.GetProductListAsync();
        await service.GetProductListAsync();
        Assert.Equal(1, requests);

        completion.SetResult(Json(Page(1, 1, new Dish { Id = 3 })));
        await first;

        Assert.Equal(3, Assert.Single(service.Dishes).Id);
        Assert.False(service.IsLoading);
    }

    private static DataService Create(HttpClient http, int pageSize = 3) => new(http,
        new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["PageSize"] = pageSize.ToString()
        }).Build());

    private static ResponseData<ListModel<Dish>> Page(int current, int total, params Dish[] dishes) =>
        ResponseData<ListModel<Dish>>.Success(new ListModel<Dish>
        {
            CurrentPage = current, TotalPages = total, Items = dishes.ToList()
        });

    private static HttpResponseMessage Json<T>(ResponseData<T> data, HttpStatusCode status = HttpStatusCode.OK) =>
        new(status) { Content = JsonContent.Create(data) };

    private static HttpClient Client(Func<HttpRequestMessage, HttpResponseMessage> handler) =>
        new(new Handler(request => Task.FromResult(handler(request)))) { BaseAddress = new Uri("http://localhost:5002/api/") };

    private sealed class Handler(Func<HttpRequestMessage, Task<HttpResponseMessage>> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            respond(request);
    }
}
