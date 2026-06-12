using System.ComponentModel.DataAnnotations;
using ComicShop.Models;

namespace ComicShop.Models.ViewModels;

public class ProfileViewModel
{
    [Required(ErrorMessage = "Името е задължително")]
    [StringLength(50)]
    [Display(Name = "Собствено име")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Фамилията е задължителна")]
    [StringLength(50)]
    [Display(Name = "Фамилия")]
    public string LastName { get; set; } = string.Empty;

    [StringLength(300)]
    [Display(Name = "Адрес")]
    public string? Address { get; set; }

    [Display(Name = "Имейл")]
    public string? Email { get; set; }

    public IEnumerable<Order> Orders { get; set; } = new List<Order>();
}
