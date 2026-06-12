using System.ComponentModel.DataAnnotations;

namespace ComicShop.Models;

public class Series
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Името е задължително")]
    [StringLength(150)]
    [Display(Name = "Серия")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Описание")]
    public string? Description { get; set; }

    [Required]
    [Display(Name = "Издател")]
    public int PublisherId { get; set; }

    public Publisher Publisher { get; set; } = null!;
    public ICollection<Comic> Comics { get; set; } = new List<Comic>();
}
