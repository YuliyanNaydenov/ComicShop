using ComicShop.Data;
using ComicShop.Models;
using ComicShop.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComicShop.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public ProfileController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    // GET: /Profile
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();

        var orders = await _db.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Comic)
            .Where(o => o.UserId == user.Id)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        var viewModel = new ProfileViewModel
        {
            FirstName = user.FirstName,
            LastName = user.LastName,
            Address = user.Address,
            Email = user.Email,
            Orders = orders
        };

        return View(viewModel);
    }

    // GET: /Profile/OrderDetails/5
    public async Task<IActionResult> OrderDetails(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();

        var order = await _db.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Comic)
                    .ThenInclude(c => c!.Publisher)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Comic)
                    .ThenInclude(c => c!.Format)
            .FirstOrDefaultAsync(o => o.Id == id && o.UserId == user.Id);

        if (order == null) return NotFound();

        return View(order);
    }

    // POST: /Profile/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProfileViewModel model)
    {
        if (!ModelState.IsValid)
            return View("Index", model);

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();

        user.FirstName = model.FirstName;
        user.LastName = model.LastName;
        user.Address = model.Address;

        await _userManager.UpdateAsync(user);
        TempData["Success"] = "Профилът е обновен успешно!";
        return RedirectToAction("Index");
    }
}
