using ComicShop.Models;

namespace ComicShop.Models.ViewModels;

public class HomeViewModel
{
    public IEnumerable<Comic> NewArrivals { get; set; } = new List<Comic>();
    public IEnumerable<Comic> OnSale { get; set; } = new List<Comic>();
    public IEnumerable<Comic> Featured { get; set; } = new List<Comic>();
    public IEnumerable<Publisher> Publishers { get; set; } = new List<Publisher>();
}
