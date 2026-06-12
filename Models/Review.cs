using System.ComponentModel.DataAnnotations;

namespace ComicShop.Models;

public class Review
{
    public int Id { get; set; }
    public int ComicId { get; set; }
    public string UserId { get; set; } = string.Empty;

    [Required]
    [Range(1, 5, ErrorMessage = "Оценката трябва да е между 1 и 5")]
    [Display(Name = "Оценка")]
    public int Rating { get; set; }

    [StringLength(1000)]
    [Display(Name = "Коментар")]
    public string? Comment { get; set; }

    [Display(Name = "Дата")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Comic Comic { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
}
