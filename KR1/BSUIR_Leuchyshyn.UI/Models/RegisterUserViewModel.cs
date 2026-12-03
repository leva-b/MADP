using System.ComponentModel.DataAnnotations;

namespace BSUIR_Leuchyshyn.UI.Models;

public sealed class RegisterUserViewModel
{
    [Required(ErrorMessage = "Введите email.")]
    [EmailAddress(ErrorMessage = "Введите корректный email.")]
    [StringLength(254)]
    [Display(Name = "Электронная почта")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Введите пароль.")]
    [StringLength(128, MinimumLength = 8, ErrorMessage = "Пароль должен содержать от 8 до 128 символов.")]
    [DataType(DataType.Password)]
    [Display(Name = "Пароль")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Подтвердите пароль.")]
    [Compare(nameof(Password), ErrorMessage = "Пароли не совпадают.")]
    [DataType(DataType.Password)]
    [Display(Name = "Подтверждение пароля")]
    public string ConfirmPassword { get; set; } = "";

    [Display(Name = "Аватар")]
    public IFormFile? Avatar { get; set; }
}
