using ComicShop.Data;
using ComicShop.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComicShop.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class PublishersController : Controller
{
    private readonly ApplicationDbContext _db;

    public PublishersController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var publishers = await _db.Publishers
            .Include(p => p.Comics)
            .ToListAsync();
        return View(publishers);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Publisher publisher)
    {
        if (ModelState.IsValid)
        {
            _db.Publishers.Add(publisher);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Издателят е добавен успешно!";
            return RedirectToAction("Index");
        }
        return View(publisher);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var publisher = await _db.Publishers.FindAsync(id);
        if (publisher == null) return NotFound();
        return View(publisher);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Publisher publisher)
    {
        if (id != publisher.Id) return NotFound();

        if (ModelState.IsValid)
        {
            _db.Publishers.Update(publisher);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Издателят е редактиран успешно!";
            return RedirectToAction("Index");
        }
        return View(publisher);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var publisher = await _db.Publishers
            .Include(p => p.Comics)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (publisher == null) return NotFound();
        return View(publisher);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var publisher = await _db.Publishers.FindAsync(id);
        if (publisher != null)
        {
            _db.Publishers.Remove(publisher);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Издателят е изтрит успешно!";
        }
        return RedirectToAction("Index");
    }
}
