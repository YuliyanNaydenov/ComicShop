using ComicShop.Data;
using ComicShop.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComicShop.Controllers;

[Authorize]
public class WishlistController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public WishlistController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    // GET: /Wishlist
    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);
        var wishlistItems = await _db.WishlistItems
            .Include(w => w.Comic)
                .ThenInclude(c => c.Publisher)
            .Include(w => w.Comic)
                .ThenInclude(c => c.Format)
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.AddedAt)
            .ToListAsync();

        return View(wishlistItems);
    }

    // POST: /Wishlist/Toggle
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int comicId)
    {
        var userId = _userManager.GetUserId(User);
        var existing = await _db.WishlistItems
            .FirstOrDefaultAsync(w => w.UserId == userId && w.ComicId == comicId);

        if (existing != null)
        {
            _db.WishlistItems.Remove(existing);
            TempData["Success"] = "Премахнато от списъка с желания.";
        }
        else
        {
            _db.WishlistItems.Add(new WishlistItem
            {
                UserId = userId!,
                ComicId = comicId,
                AddedAt = DateTime.UtcNow
            });
            TempData["Success"] = "Добавено в списъка с желания!";
        }

        await _db.SaveChangesAsync();
        return RedirectToAction("Details", "Comics", new { id = comicId });
    }

    // POST: /Wishlist/Remove
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int wishlistItemId)
    {
        var userId = _userManager.GetUserId(User);
        var item = await _db.WishlistItems
            .FirstOrDefaultAsync(w => w.Id == wishlistItemId && w.UserId == userId);

        if (item != null)
        {
            _db.WishlistItems.Remove(item);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Премахнато от списъка с желания.";
        }

        return RedirectToAction("Index");
    }
}
