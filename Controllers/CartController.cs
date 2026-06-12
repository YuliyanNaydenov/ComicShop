using ComicShop.Data;
using ComicShop.Models;
using ComicShop.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComicShop.Controllers;

[Authorize]
public class CartController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public CartController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    // GET: /Cart
    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);
        var cartItems = await _db.CartItems
            .Include(c => c.Comic)
                .ThenInclude(c => c.Publisher)
            .Include(c => c.Comic)
                .ThenInclude(c => c.Format)
            .Where(c => c.UserId == userId)
            .ToListAsync();

        var viewModel = new CartViewModel { CartItems = cartItems };
        return View(viewModel);
    }

    // POST: /Cart/Add
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int comicId, int quantity = 1)
    {
        var userId = _userManager.GetUserId(User);
        var comic = await _db.Comics.FindAsync(comicId);

        if (comic == null || !comic.IsInStock)
        {
            TempData["Error"] = "Комиксът не е наличен.";
            return RedirectToAction("Details", "Comics", new { id = comicId });
        }

        var existingItem = await _db.CartItems
            .FirstOrDefaultAsync(c => c.UserId == userId && c.ComicId == comicId);

        var currentInCart = existingItem?.Quantity ?? 0;
        var newTotal = currentInCart + quantity;

        if (newTotal > comic.Stock)
        {
            TempData["Error"] = $"Не може да добавиш повече от наличните {comic.Stock} бр.";
            return RedirectToAction("Details", "Comics", new { id = comicId });
        }

        if (existingItem != null)
        {
            existingItem.Quantity = newTotal;
            _db.CartItems.Update(existingItem);
        }
        else
        {
            var cartItem = new CartItem
            {
                UserId = userId!,
                ComicId = comicId,
                Quantity = quantity,
                AddedAt = DateTime.UtcNow
            };
            _db.CartItems.Add(cartItem);
        }

        await _db.SaveChangesAsync();
        TempData["Success"] = "Комиксът е добавен в кошницата!";
        return RedirectToAction("Index");
    }

    // POST: /Cart/UpdateQuantity
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateQuantity(int cartItemId, int quantity)
    {
        var userId = _userManager.GetUserId(User);
        var cartItem = await _db.CartItems
            .FirstOrDefaultAsync(c => c.Id == cartItemId && c.UserId == userId);

        if (cartItem == null)
            return NotFound();

        if (quantity <= 0)
        {
            _db.CartItems.Remove(cartItem);
        }
        else
        {
            // Провери наличността
            var comic = await _db.Comics.FindAsync(cartItem.ComicId);
            if (comic != null && quantity > comic.Stock)
            {
                TempData["Error"] = $"Максималното налично количество е {comic.Stock} бр.";
                return RedirectToAction("Index");
            }

            cartItem.Quantity = quantity;
            _db.CartItems.Update(cartItem);
        }

        await _db.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    // POST: /Cart/Remove
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int cartItemId)
    {
        var userId = _userManager.GetUserId(User);
        var cartItem = await _db.CartItems
            .FirstOrDefaultAsync(c => c.Id == cartItemId && c.UserId == userId);

        if (cartItem != null)
        {
            _db.CartItems.Remove(cartItem);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Артикулът е премахнат от кошницата.";
        }

        return RedirectToAction("Index");
    }
}
