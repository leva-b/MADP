using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace BSUIR_Leuchyshyn.API.Data.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261116000100_InitialCreate")]
public class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Categories",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                NormalizedName = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_Categories", category => category.Id));

        migrationBuilder.CreateTable(
            name: "Dishes",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                CategoryId = table.Column<int>(type: "INTEGER", nullable: false),
                Price = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                Image = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                MimeType = table.Column<string>(type: "TEXT", maxLength: 60, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Dishes", dish => dish.Id);
                table.ForeignKey("FK_Dishes_Categories_CategoryId", dish => dish.CategoryId,
                    "Categories", "Id", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex("IX_Categories_NormalizedName", "Categories", "NormalizedName", unique: true);
        migrationBuilder.CreateIndex("IX_Dishes_CategoryId", "Dishes", "CategoryId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("Dishes");
        migrationBuilder.DropTable("Categories");
    }

    protected override void BuildTargetModel(ModelBuilder modelBuilder) => InitialSchema.Build(modelBuilder);
}
