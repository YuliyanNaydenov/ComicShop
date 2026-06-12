using ComicShop.Data;
using ComicShop.Models;
using ComicShop.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComicShop.Controllers;

[Authorize]
public class OrderController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public OrderController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    // GET: /Order/Checkout
    public async Task<IActionResult> Checkout()
    {
        var userId = _userManager.GetUserId(User);
        var cartItems = await _db.CartItems
            .Include(c => c.Comic)
            .Where(c => c.UserId == userId)
            .ToListAsync();

        if (!cartItems.Any())
        {
            TempData["Error"] = "Кошницата е празна.";
            return RedirectToAction("Index", "Cart");
        }

        var user = await _userManager.GetUserAsync(User);
        var viewModel = new CheckoutViewModel
        {
            CartItems = cartItems,
            ShippingAddress = user?.Address ?? string.Empty
        };

        return View(viewModel);
    }

    // POST: /Order/Checkout
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutViewModel model)
    {
        var userId = _userManager.GetUserId(User);
        var cartItems = await _db.CartItems
            .Include(c => c.Comic)
            .Where(c => c.UserId == userId)
            .ToListAsync();

        if (!cartItems.Any())
        {
            TempData["Error"] = "Кошницата е празна.";
            return RedirectToAction("Index", "Cart");
        }

        model.CartItems = cartItems;

        if (!ModelState.IsValid)
            return View(model);

        // Create order
        var order = new Order
        {
            UserId = userId!,
            ShippingAddress = model.ShippingAddress,
            Notes = model.Notes,
            Status = OrderStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            TotalAmount = cartItems.Sum(i => i.Comic.CurrentPrice * i.Quantity)
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        // Create order items
        foreach (var item in cartItems)
        {
            var orderItem = new OrderItem
            {
                OrderId = order.Id,
                ComicId = item.ComicId,
                Quantity = item.Quantity,
                UnitPrice = item.Comic.CurrentPrice
            };
            _db.OrderItems.Add(orderItem);

            // Reduce stock
            var comic = await _db.Comics.FindAsync(item.ComicId);
            if (comic != null)
                comic.Stock -= item.Quantity;
        }

        // Clear cart
        _db.CartItems.RemoveRange(cartItems);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Поръчката #{order.Id} е направена успешно!";
        return RedirectToAction("Confirmation", new { id = order.Id });
    }

    // GET: /Order/Confirmation/5
    public async Task<IActionResult> Confirmation(int id)
    {
        var userId = _userManager.GetUserId(User);
        var order = await _db.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Comic)
            .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

        if (order == null)
            return NotFound();

        return View(order);
    }
}
