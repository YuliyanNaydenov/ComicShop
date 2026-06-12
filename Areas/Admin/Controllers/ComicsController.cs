using ComicShop.Data;
using ComicShop.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ComicShop.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ComicsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _env;

    public ComicsController(ApplicationDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    // GET: Admin/Comics
    public async Task<IActionResult> Index(string? search, int? publisherId, int? formatId, string? stock, string? sort)
    {
        var query = _db.Comics
            .Include(c => c.Publisher)
            .Include(c => c.Format)
            .Include(c => c.Genre)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(c => c.Title.Contains(search));

        if (publisherId.HasValue)
            query = query.Where(c => c.PublisherId == publisherId);

        if (formatId.HasValue)
            query = query.Where(c => c.FormatId == formatId);

        if (stock == "instock")
            query = query.Where(c => c.Stock > 0);
        else if (stock == "outofstock")
            query = query.Where(c => c.Stock == 0);
        else if (stock == "sale")
            query = query.Where(c => c.IsOnSale);

        query = sort switch
        {
            "title_asc"  => query.OrderBy(c => c.Title),
            "title_desc" => query.OrderByDescending(c => c.Title),
            _            => query.OrderByDescending(c => c.CreatedAt)
        };

        var comics = await query.ToListAsync();

        ViewBag.Publishers = new SelectList(await _db.Publishers.ToListAsync(), "Id", "Name", publisherId);
        ViewBag.Formats    = new SelectList(await _db.Formats.ToListAsync(),    "Id", "Name", formatId);
        ViewBag.Search     = search;
        ViewBag.Stock      = stock;
        ViewBag.Sort       = sort;

        return View(comics);
    }

    // GET: Admin/Comics/Create
    public async Task<IActionResult> Create()
    {
        await PopulateDropdowns();
        return View();
    }

    // POST: Admin/Comics/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Comic comic, IFormFile? imageFile, string? newGenreName, string? newSeriesName)
    {
        comic.GenreId  = await ResolveGenreId(comic.GenreId, newGenreName);
        comic.SeriesId = await ResolveSeriesId(comic.SeriesId, newSeriesName, comic.PublisherId);

        // Изчисти ModelState за тези полета — стойностите са вече разрешени
        ModelState.Remove(nameof(Comic.GenreId));
        ModelState.Remove(nameof(Comic.SeriesId));

        if (ModelState.IsValid)
        {
            if (imageFile != null && imageFile.Length > 0)
                comic.ImageUrl = await SaveImage(imageFile);

            comic.CreatedAt = DateTime.UtcNow;
            _db.Comics.Add(comic);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Комиксът е добавен успешно!";
            return RedirectToAction("Index");
        }

        await PopulateDropdowns(comic);
        return View(comic);
    }

    // GET: Admin/Comics/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var comic = await _db.Comics.FindAsync(id);
        if (comic == null) return NotFound();

        await PopulateDropdowns(comic);
        return View(comic);
    }

    // POST: Admin/Comics/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Comic comic, IFormFile? imageFile, string? newGenreName, string? newSeriesName)
    {
        if (id != comic.Id) return NotFound();

        comic.GenreId  = await ResolveGenreId(comic.GenreId, newGenreName);
        comic.SeriesId = await ResolveSeriesId(comic.SeriesId, newSeriesName, comic.PublisherId);

        ModelState.Remove(nameof(Comic.GenreId));
        ModelState.Remove(nameof(Comic.SeriesId));

        if (ModelState.IsValid)
        {
            var existing = await _db.Comics.FindAsync(id);
            if (existing == null) return NotFound();

            existing.Title = comic.Title;
            existing.Description = comic.Description;
            existing.Price = comic.Price;
            existing.SalePrice = comic.SalePrice;
            existing.IsOnSale = comic.IsOnSale;
            existing.Stock = comic.Stock;
            existing.ISBN = comic.ISBN;
            existing.IssueNumber = comic.IssueNumber;
            existing.PublishedDate = comic.PublishedDate;
            existing.PublisherId = comic.PublisherId;
            existing.FormatId = comic.FormatId;
            existing.SeriesId = comic.SeriesId;
            existing.GenreId = comic.GenreId;

            if (imageFile != null && imageFile.Length > 0)
                existing.ImageUrl = await SaveImage(imageFile);

            await _db.SaveChangesAsync();
            TempData["Success"] = "Комиксът е редактиран успешно!";
            return RedirectToAction("Index");
        }

        await PopulateDropdowns(comic);
        return View(comic);
    }

    // GET: Admin/Comics/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var comic = await _db.Comics
            .Include(c => c.Publisher)
            .Include(c => c.Format)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (comic == null) return NotFound();
        return View(comic);
    }

    // POST: Admin/Comics/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var comic = await _db.Comics.FindAsync(id);
        if (comic != null)
        {
            _db.Comics.Remove(comic);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Комиксът е изтрит успешно!";
        }
        return RedirectToAction("Index");
    }

    private async Task<int?> ResolveGenreId(int? currentId, string? newName)
    {
        if (!string.IsNullOrWhiteSpace(newName))
        {
            var existing = await _db.Genres.FirstOrDefaultAsync(g => g.Name == newName.Trim());
            if (existing != null) return existing.Id;
            var genre = new Genre { Name = newName.Trim() };
            _db.Genres.Add(genre);
            await _db.SaveChangesAsync();
            return genre.Id;
        }
        return currentId;
    }

    private async Task<int?> ResolveSeriesId(int? currentId, string? newName, int publisherId)
    {
        if (!string.IsNullOrWhiteSpace(newName))
        {
            var existing = await _db.Series.FirstOrDefaultAsync(s => s.Name == newName.Trim());
            if (existing != null) return existing.Id;
            // Нова серия — използва PublisherId на комикса
            if (publisherId > 0)
            {
                var series = new Series { Name = newName.Trim(), PublisherId = publisherId };
                _db.Series.Add(series);
                await _db.SaveChangesAsync();
                return series.Id;
            }
        }
        return currentId;
    }

    private async Task PopulateDropdowns(Comic? comic = null)
    {
        ViewBag.Publishers  = new SelectList(await _db.Publishers.ToListAsync(), "Id", "Name", comic?.PublisherId);
        ViewBag.Formats     = new SelectList(await _db.Formats.ToListAsync(),    "Id", "Name", comic?.FormatId);
        ViewBag.GenresList  = await _db.Genres.OrderBy(g => g.Name).ToListAsync();
        ViewBag.SeriesList  = await _db.Series.OrderBy(s => s.Name).ToListAsync();
    }

    private async Task<string> SaveImage(IFormFile imageFile)
    {
        var uploadsDir = Path.Combine(_env.WebRootPath, "images", "comics");
        Directory.CreateDirectory(uploadsDir);
        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
        var filePath = Path.Combine(uploadsDir, fileName);
        using var stream = new FileStream(filePath, FileMode.Create);
        await imageFile.CopyToAsync(stream);
        return "/images/comics/" + fileName;
    }
}
