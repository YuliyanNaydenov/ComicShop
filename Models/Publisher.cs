using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ComicShop.Models;

public class Publisher
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Името е задължително")]
    [StringLength(100)]
    [Display(Name = "Издател")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Описание")]
    public string? Description { get; set; }

    [Display(Name = "Лого")]
    public string? LogoUrl { get; set; }

    [ValidateNever]
    public ICollection<Comic> Comics { get; set; } = new List<Comic>();
    [ValidateNever]
    public ICollection<Series> Series { get; set; } = new List<Series>();
}
