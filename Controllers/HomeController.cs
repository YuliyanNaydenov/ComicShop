using ComicShop.Data;
using ComicShop.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComicShop.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;

    public HomeController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var viewModel = new HomeViewModel
        {
            NewArrivals = await _db.Comics
                .Include(c => c.Publisher)
                .Include(c => c.Format)
                .OrderByDescending(c => c.CreatedAt)
                .Take(6)
                .ToListAsync(),

            OnSale = await _db.Comics
                .Include(c => c.Publisher)
                .Include(c => c.Format)
                .Where(c => c.IsOnSale)
                .OrderByDescending(c => c.CreatedAt)
                .Take(6)
                .ToListAsync(),

            Publishers = await _db.Publishers
                .Take(8)
                .ToListAsync()
        };

        return View(viewModel);
    }
}
