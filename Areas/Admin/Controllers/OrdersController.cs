using ComicShop.Data;
using ComicShop.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComicShop.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class OrdersController : Controller
{
    private readonly ApplicationDbContext _db;

    public OrdersController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var orders = await _db.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
        return View(orders);
    }

    public async Task<IActionResult> Details(int id)
    {
        var order = await _db.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Comic)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return NotFound();
        return View(order);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, OrderStatus status)
    {
        var order = await _db.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return NotFound();

        // При анулиране — върни наличността в склада
        if (status == OrderStatus.Cancelled && order.Status != OrderStatus.Cancelled)
        {
            foreach (var item in order.OrderItems)
            {
                var comic = await _db.Comics.FindAsync(item.ComicId);
                if (comic != null)
                    comic.Stock += item.Quantity;
            }
        }
        // При връщане от Cancelled към активен статус — извади наличността обратно
        else if (order.Status == OrderStatus.Cancelled && status != OrderStatus.Cancelled)
        {
            foreach (var item in order.OrderItems)
            {
                var comic = await _db.Comics.FindAsync(item.ComicId);
                if (comic != null)
                    comic.Stock -= item.Quantity;
            }
        }

        order.Status = status;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Статусът на поръчката е обновен!";
        return RedirectToAction("Details", new { id });
    }
}
