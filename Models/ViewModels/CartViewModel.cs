using ComicShop.Models;

namespace ComicShop.Models.ViewModels;

public class CartViewModel
{
    public IEnumerable<CartItem> CartItems { get; set; } = new List<CartItem>();
    public decimal Total => CartItems.Sum(i => i.Comic.CurrentPrice * i.Quantity);
    public int ItemCount => CartItems.Sum(i => i.Quantity);
}
