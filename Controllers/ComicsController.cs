using ComicShop.Data;
using ComicShop.Models;
using ComicShop.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComicShop.Controllers;

public class ComicsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public ComicsController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    // GET: /Comics
    public async Task<IActionResult> Index(string? searchTerm, int? publisherId,
        int? formatId, int? genreId, decimal? minPrice, decimal? maxPrice,
        bool onSaleOnly = false, int page = 1)
    {
        const int pageSize = 12;

        var query = _db.Comics
            .Include(c => c.Publisher)
            .Include(c => c.Format)
            .Include(c => c.Genre)
            .AsQueryable();

        // Filters
        if (!string.IsNullOrWhiteSpace(searchTerm))
            query = query.Where(c => c.Title.Contains(searchTerm) ||
                                     (c.Series != null && c.Series.Name.Contains(searchTerm)));

        if (publisherId.HasValue)
            query = query.Where(c => c.PublisherId == publisherId.Value);

        if (formatId.HasValue)
            query = query.Where(c => c.FormatId == formatId.Value);

        if (genreId.HasValue)
            query = query.Where(c => c.GenreId == genreId.Value);

        if (minPrice.HasValue)
            query = query.Where(c => c.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(c => c.Price <= maxPrice.Value);

        if (onSaleOnly)
            query = query.Where(c => c.IsOnSale);

        var totalItems = await query.CountAsync();
        var comics = await query
            .OrderByDescending(c => c.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var viewModel = new ComicCatalogViewModel
        {
            Comics = comics,
            Publishers = await _db.Publishers.ToListAsync(),
            Formats = await _db.Formats.ToListAsync(),
            Genres = await _db.Genres.ToListAsync(),
            SearchTerm = searchTerm,
            PublisherId = publisherId,
            FormatId = formatId,
            GenreId = genreId,
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            OnSaleOnly = onSaleOnly,
            CurrentPage = page,
            TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize),
            PageSize = pageSize
        };

        return View(viewModel);
    }

    // GET: /Comics/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var comic = await _db.Comics
            .Include(c => c.Publisher)
            .Include(c => c.Format)
            .Include(c => c.Series)
            .Include(c => c.Genre)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (comic == null)
            return NotFound();

        var reviews = await _db.Reviews
            .Include(r => r.User)
            .Where(r => r.ComicId == id)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        var userId = _userManager.GetUserId(User);
        var isInWishlist = userId != null &&
            await _db.WishlistItems.AnyAsync(w => w.UserId == userId && w.ComicId == id);
        var userHasReviewed = userId != null &&
            await _db.Reviews.AnyAsync(r => r.UserId == userId && r.ComicId == id);

        var viewModel = new ComicDetailsViewModel
        {
            Comic = comic,
            Reviews = reviews,
            AverageRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0,
            IsInWishlist = isInWishlist,
            UserHasReviewed = userHasReviewed
        };

        return View(viewModel);
    }

    // POST: /Comics/AddReview
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReview(int comicId, int rating, string? comment)
    {
        var userId = _userManager.GetUserId(User);
        var alreadyReviewed = await _db.Reviews
            .AnyAsync(r => r.UserId == userId && r.ComicId == comicId);

        if (!alreadyReviewed && rating >= 1 && rating <= 5)
        {
            var review = new Review
            {
                ComicId = comicId,
                UserId = userId!,
                Rating = rating,
                Comment = comment,
                CreatedAt = DateTime.UtcNow
            };
            _db.Reviews.Add(review);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Ревюто е добавено успешно!";
        }

        return RedirectToAction("Details", new { id = comicId });
    }
}
