using System.ComponentModel.DataAnnotations;

namespace ComicShop.Models;

public class Format
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Името е задължително")]
    [StringLength(50)]
    [Display(Name = "Формат")]
    public string Name { get; set; } = string.Empty;
    // Comic Book, Trade Paperback, Hardcover, Omnibus

    [Display(Name = "Описание")]
    public string? Description { get; set; }

    public ICollection<Comic> Comics { get; set; } = new List<Comic>();
}
