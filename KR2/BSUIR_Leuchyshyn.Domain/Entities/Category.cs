using System.ComponentModel.DataAnnotations;

namespace BSUIR_Leuchyshyn.Domain.Entities;

public class Category
{
    public int Id { get; set; }

    [Required, MaxLength(80)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string NormalizedName { get; set; } = string.Empty;
}
