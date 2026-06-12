using ComicShop.Models;

namespace ComicShop.Models.ViewModels;

public class AdminDashboardViewModel
{
    public int TotalComics { get; set; }
    public int TotalOrders { get; set; }
    public int TotalUsers { get; set; }
    public decimal TotalRevenue { get; set; }
    public IEnumerable<Order> RecentOrders { get; set; } = new List<Order>();
    public IEnumerable<Comic> TopComics { get; set; } = new List<Comic>();
}
