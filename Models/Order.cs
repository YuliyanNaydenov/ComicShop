using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ComicShop.Models;

public enum OrderStatus
{
    Pending,
    Processing,
    Shipped,
    Delivered,
    Cancelled
}

public class Order
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Display(Name = "Дата на поръчка")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Display(Name = "Статус")]
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Обща сума")]
    public decimal TotalAmount { get; set; }

    [Required(ErrorMessage = "Адресът за доставка е задължителен")]
    [StringLength(300)]
    [Display(Name = "Адрес за доставка")]
    public string ShippingAddress { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Бележки")]
    public string? Notes { get; set; }

    // Navigation
    [ValidateNever]
    public ApplicationUser User { get; set; } = null!;
    [ValidateNever]
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
