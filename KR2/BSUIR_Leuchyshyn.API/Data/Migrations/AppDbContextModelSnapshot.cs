using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace BSUIR_Leuchyshyn.API.Data.Migrations;

[DbContext(typeof(AppDbContext))]
public class AppDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder) => InitialSchema.Build(modelBuilder);
}

internal static class InitialSchema
{
    public static void Build(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "9.0.15");
        modelBuilder.Entity("BSUIR_Leuchyshyn.Domain.Entities.Category", category =>
        {
            category.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            category.Property<string>("Name").IsRequired().HasMaxLength(80).HasColumnType("TEXT");
            category.Property<string>("NormalizedName").IsRequired().HasMaxLength(80).HasColumnType("TEXT");
            category.HasKey("Id");
            category.HasIndex("NormalizedName").IsUnique();
            category.ToTable("Categories");
        });
        modelBuilder.Entity("BSUIR_Leuchyshyn.Domain.Entities.Dish", dish =>
        {
            dish.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            dish.Property<int>("CategoryId").HasColumnType("INTEGER");
            dish.Property<string>("Description").IsRequired().HasMaxLength(500).HasColumnType("TEXT");
            dish.Property<string>("Image").HasMaxLength(500).HasColumnType("TEXT");
            dish.Property<string>("MimeType").HasMaxLength(60).HasColumnType("TEXT");
            dish.Property<string>("Name").IsRequired().HasMaxLength(100).HasColumnType("TEXT");
            dish.Property<decimal>("Price").HasPrecision(10, 2).HasColumnType("TEXT");
            dish.HasKey("Id");
            dish.HasIndex("CategoryId");
            dish.ToTable("Dishes");
        });
        modelBuilder.Entity("BSUIR_Leuchyshyn.Domain.Entities.Dish", dish =>
        {
            dish.HasOne("BSUIR_Leuchyshyn.Domain.Entities.Category", "Category")
                .WithMany().HasForeignKey("CategoryId").OnDelete(DeleteBehavior.Restrict).IsRequired();
            dish.Navigation("Category");
        });
    }
}
