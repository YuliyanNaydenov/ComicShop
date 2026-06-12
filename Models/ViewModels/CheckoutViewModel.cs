using System.ComponentModel.DataAnnotations;
using ComicShop.Models;

namespace ComicShop.Models.ViewModels;

public class CheckoutViewModel
{
    [Required(ErrorMessage = "Адресът за доставка е задължителен")]
    [StringLength(300)]
    [Display(Name = "Адрес за доставка")]
    public string ShippingAddress { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Бележки към поръчката")]
    public string? Notes { get; set; }

    public IEnumerable<CartItem> CartItems { get; set; } = new List<CartItem>();
    public decimal Total => CartItems.Sum(i => i.Comic.CurrentPrice * i.Quantity);
}
