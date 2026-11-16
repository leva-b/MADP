using BSUIR_Leuchyshyn.API.Data;
using BSUIR_Leuchyshyn.API.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ImageStore>();

var app = builder.Build();

app.UseStaticFiles();
app.MapControllers();

await DbInitializer.SeedData(app);
app.Run();
