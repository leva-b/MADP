using BSUIR_Leuchyshyn.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BSUIR_Leuchyshyn.API.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Dish> Dishes => Set<Dish>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasIndex(category => category.NormalizedName).IsUnique();
        modelBuilder.Entity<Dish>().HasOne(dish => dish.Category)
            .WithMany()
            .HasForeignKey(dish => dish.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Dish>().Property(dish => dish.Price).HasPrecision(10, 2);
    }
}
