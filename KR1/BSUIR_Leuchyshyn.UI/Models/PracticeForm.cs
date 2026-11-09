using System.ComponentModel.DataAnnotations;

namespace BSUIR_Leuchyshyn.UI.Models;

public class PracticeForm
{
    [Range(1, 3, ErrorMessage = "Выберите пункт списка.")]
    public int Item { get; set; } = 1;

    public bool Checkbox1 { get; set; }

    public bool Checkbox2 { get; set; }

    [Range(1, 3, ErrorMessage = "Выберите один из вариантов.")]
    public int Radio { get; set; } = 1;

    [Display(Name = "Логин")]
    public string? Login { get; set; }

    [Display(Name = "Пароль")]
    [DataType(DataType.Password)]
    public string? Password { get; set; }
}
