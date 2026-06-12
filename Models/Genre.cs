using System.ComponentModel.DataAnnotations;

namespace ComicShop.Models;

public class Genre
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Името е задължително")]
    [StringLength(50)]
    [Display(Name = "Жанр")]
    public string Name { get; set; } = string.Empty;
    // Action, Horror, Sci-Fi, Fantasy, Superhero...

    public ICollection<Comic> Comics { get; set; } = new List<Comic>();
}
