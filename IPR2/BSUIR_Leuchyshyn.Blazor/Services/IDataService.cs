using BSUIR_Leuchyshyn.Domain.Entities;

namespace BSUIR_Leuchyshyn.Blazor.Services;

public interface IDataService
{
    event Action? DataLoaded;
    List<Category> Categories { get; }
    List<Dish> Dishes { get; }
    bool Success { get; }
    string? ErrorMessage { get; }
    bool IsLoading { get; }
    int TotalPages { get; }
    int CurrentPage { get; set; }
    Category? SelectedCategory { get; set; }

    Task GetProductListAsync();
    Task GetCategoryListAsync();
}
