using System.ComponentModel.DataAnnotations;

namespace BSUIR_Leuchyshyn.Domain.Entities;

public class Dish
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите название блюда."), StringLength(100)]
    [Display(Name = "Название")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите описание."), StringLength(500)]
    [Display(Name = "Описание")]
    public string Description { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Выберите категорию.")]
    [Display(Name = "Категория")]
    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    [Range(typeof(decimal), "0.01", "10000", ErrorMessage = "Цена должна быть от 0,01 до 10 000 руб.")]
    [Display(Name = "Цена, руб.")]
    public decimal Price { get; set; }

    [MaxLength(500)]
    public string? Image { get; set; }

    [MaxLength(60)]
    public string? MimeType { get; set; }
}
