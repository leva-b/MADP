using BSUIR_Leuchyshyn.API.Services;
using BSUIR_Leuchyshyn.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BSUIR_Leuchyshyn.API.Data;

public static class DbInitializer
{
    public static async Task SeedData(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await context.Database.MigrateAsync();

        if (await context.Categories.AnyAsync())
            return;

        var images = scope.ServiceProvider.GetRequiredService<ImageStore>();
        var soups = new Category { Name = "Супы", NormalizedName = "soups" };
        var mains = new Category { Name = "Основные блюда", NormalizedName = "main-dishes" };
        var desserts = new Category { Name = "Десерты", NormalizedName = "desserts" };
        context.Categories.AddRange(soups, mains, desserts);

        Dish Create(string name, string desc, decimal price, Category category, string image)
        {
            var path = images.CopySeedImage(image);
            return new Dish
            {
                Name = name, Description = desc, Price = price, Category = category,
                Image = path, MimeType = ImageStore.MimeType(path)
            };
        }

        context.Dishes.AddRange(
            Create("Салат «Цезарь»", "Куриное филе, хрустящий салат, сухарики и пармезан.", 18.50m, mains, "caesar.png"),
            Create("Борщ со сметаной", "Свекольный суп с овощами, зеленью и сметаной.", 9.90m, soups, "borscht.png"),
            Create("Грибной крем-суп", "Нежный сливочный суп с шампиньонами.", 11.50m, soups, "mushroom.png"),
            Create("Паста карбонара", "Спагетти с беконом, сыром и сливочным соусом.", 22.00m, mains, "carbonara.png"),
            Create("Драники", "Картофельные драники с хрустящей корочкой и сметаной.", 12.90m, mains, "draniki.png"),
            Create("Курица на гриле", "Сочное куриное филе с запечёнными овощами.", 23.50m, mains, "chicken.png"),
            Create("Чизкейк", "Классический сливочный чизкейк со свежими ягодами.", 10.50m, desserts, "cheesecake.png"),
            Create("Шоколадный брауни", "Насыщенный шоколадный десерт с малиной.", 9.50m, desserts, "brownie.png"),
            Create("Булочка с корицей", "Мягкая булочка с корицей и сахарной глазурью.", 7.50m, desserts, "cinnamon.png"));

        await context.SaveChangesAsync();
    }
}
