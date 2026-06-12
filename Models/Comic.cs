using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ComicShop.Models;

public class Comic
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Заглавието е задължително")]
    [StringLength(200)]
    [Display(Name = "Заглавие")]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Описание")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Цената е задължителна")]
    [Column(TypeName = "decimal(18,2)")]
    [Range(0.01, 9999.99, ErrorMessage = "Цената трябва да е между 0.01 и 9999.99")]
    [Display(Name = "Цена")]
    public decimal Price { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Намалена цена")]
    public decimal? SalePrice { get; set; }

    [Display(Name = "В намаление")]
    public bool IsOnSale { get; set; } = false;

    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "Наличността не може да е отрицателна")]
    [Display(Name = "Наличност")]
    public int Stock { get; set; } = 0;

    [Display(Name = "Снимка")]
    public string? ImageUrl { get; set; }

    [StringLength(20)]
    [Display(Name = "ISBN")]
    public string? ISBN { get; set; }

    [Display(Name = "Брой / Том")]
    public int? IssueNumber { get; set; }

    [Display(Name = "Дата на издаване")]
    public DateTime? PublishedDate { get; set; }

    [Display(Name = "Добавен на")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Foreign Keys
    [Required(ErrorMessage = "Изберете издател")]
    [Display(Name = "Издател")]
    public int PublisherId { get; set; }

    [Required(ErrorMessage = "Изберете формат")]
    [Display(Name = "Формат")]
    public int FormatId { get; set; }

    [Display(Name = "Серия")]
    public int? SeriesId { get; set; }

    [Display(Name = "Жанр")]
    public int? GenreId { get; set; }

    // Navigation properties
    [ValidateNever]
    public Publisher Publisher { get; set; } = null!;
    [ValidateNever]
    public Format Format { get; set; } = null!;
    [ValidateNever]
    public Series? Series { get; set; }
    [ValidateNever]
    public Genre? Genre { get; set; }

    [ValidateNever]
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    [ValidateNever]
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    [ValidateNever]
    public ICollection<WishlistItem> WishlistItems { get; set; } = new List<WishlistItem>();

    // Computed helpers
    public decimal CurrentPrice => IsOnSale && SalePrice.HasValue ? SalePrice.Value : Price;
    public bool IsInStock => Stock > 0;
}
