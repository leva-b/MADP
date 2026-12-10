using BSUIR_Leuchyshyn.API.Data;
using BSUIR_Leuchyshyn.API.Models;
using BSUIR_Leuchyshyn.API.Services;
using BSUIR_Leuchyshyn.Domain.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ImageStore>();
builder.Services.AddScoped<AvatarStore>();

var auth = builder.Configuration.GetSection("AuthServer").Get<AuthServerData>() ?? new();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = auth.Authority;
        options.Audience = auth.Audience;
        options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
        options.MapInboundClaims = false;
        options.TokenValidationParameters.NameClaimType = "preferred_username";
        options.TokenValidationParameters.RoleClaimType = "role";
    });
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(AuthPolicies.Admin, policy => policy.RequireRole(AuthPolicies.PowerUser));
    options.AddPolicy(AuthPolicies.AvatarUpload, policy => policy.RequireRole(AuthPolicies.AvatarUploader));
});

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

await DbInitializer.SeedData(app);
app.Run();
