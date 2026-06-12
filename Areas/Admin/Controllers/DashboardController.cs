using System.Text;
using ComicShop.Data;
using ComicShop.Models;
using ComicShop.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComicShop.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _db;

    public DashboardController(ApplicationDbContext db)
    {
        _db = db;
    }

    // GET: /Admin/Dashboard/ExportSql
    public async Task<IActionResult> ExportSql()
    {
        var sb = new StringBuilder();
        string Esc(string? s) => s == null ? "NULL" : "'" + s.Replace("'", "''") + "'";
        string EscBool(bool b) => b ? "1" : "0";
        string EscDate(DateTime? d) => d == null ? "NULL" : $"'{d.Value:yyyy-MM-dd HH:mm:ss}'";
        string EscDec(decimal? d) => d == null ? "NULL" : d.Value.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);

        sb.AppendLine("-- ================================================");
        sb.AppendLine("-- Comic Shop — Seed скрипт с текущи данни");
        sb.AppendLine($"-- Генериран: {DateTime.Now:dd.MM.yyyy HH:mm}");
        sb.AppendLine("-- ================================================");
        sb.AppendLine("USE ComicShopDb;");
        sb.AppendLine("GO");
        sb.AppendLine();

        // Publishers
        var publishers = await _db.Publishers.OrderBy(p => p.Id).ToListAsync();
        sb.AppendLine("-- Publishers");
        sb.AppendLine("SET IDENTITY_INSERT Publishers ON;");
        foreach (var p in publishers)
            sb.AppendLine($"IF NOT EXISTS (SELECT 1 FROM Publishers WHERE Id={p.Id}) INSERT INTO Publishers (Id,Name,Description,LogoUrl) VALUES ({p.Id},{Esc(p.Name)},{Esc(p.Description)},{Esc(p.LogoUrl)});");
        sb.AppendLine("SET IDENTITY_INSERT Publishers OFF;");
        sb.AppendLine();

        // Formats
        var formats = await _db.Formats.OrderBy(f => f.Id).ToListAsync();
        sb.AppendLine("-- Formats");
        sb.AppendLine("SET IDENTITY_INSERT Formats ON;");
        foreach (var f in formats)
            sb.AppendLine($"IF NOT EXISTS (SELECT 1 FROM Formats WHERE Id={f.Id}) INSERT INTO Formats (Id,Name,Description) VALUES ({f.Id},{Esc(f.Name)},{Esc(f.Description)});");
        sb.AppendLine("SET IDENTITY_INSERT Formats OFF;");
        sb.AppendLine();

        // Genres
        var genres = await _db.Genres.OrderBy(g => g.Id).ToListAsync();
        sb.AppendLine("-- Genres");
        sb.AppendLine("SET IDENTITY_INSERT Genres ON;");
        foreach (var g in genres)
            sb.AppendLine($"IF NOT EXISTS (SELECT 1 FROM Genres WHERE Id={g.Id}) INSERT INTO Genres (Id,Name) VALUES ({g.Id},{Esc(g.Name)});");
        sb.AppendLine("SET IDENTITY_INSERT Genres OFF;");
        sb.AppendLine();

        // Series
        var series = await _db.Series.OrderBy(s => s.Id).ToListAsync();
        sb.AppendLine("-- Series");
        sb.AppendLine("SET IDENTITY_INSERT Series ON;");
        foreach (var s in series)
            sb.AppendLine($"IF NOT EXISTS (SELECT 1 FROM Series WHERE Id={s.Id}) INSERT INTO Series (Id,Name,Description,PublisherId) VALUES ({s.Id},{Esc(s.Name)},{Esc(s.Description)},{s.PublisherId});");
        sb.AppendLine("SET IDENTITY_INSERT Series OFF;");
        sb.AppendLine();

        // Comics
        var comics = await _db.Comics.OrderBy(c => c.Id).ToListAsync();
        sb.AppendLine("-- Comics");
        sb.AppendLine("SET IDENTITY_INSERT Comics ON;");
        foreach (var c in comics)
        {
            var seriesId = c.SeriesId.HasValue ? c.SeriesId.ToString() : "NULL";
            var genreId  = c.GenreId.HasValue  ? c.GenreId.ToString()  : "NULL";
            sb.AppendLine(
                $"IF NOT EXISTS (SELECT 1 FROM Comics WHERE Id={c.Id}) INSERT INTO Comics " +
                $"(Id,Title,Description,Price,SalePrice,IsOnSale,Stock,ImageUrl,ISBN,IssueNumber,PublishedDate,CreatedAt,PublisherId,FormatId,SeriesId,GenreId) VALUES " +
                $"({c.Id},{Esc(c.Title)},{Esc(c.Description)},{EscDec(c.Price)},{EscDec(c.SalePrice)},{EscBool(c.IsOnSale)},{c.Stock},{Esc(c.ImageUrl)},{Esc(c.ISBN)},{(c.IssueNumber.HasValue ? c.IssueNumber.ToString() : "NULL")},{EscDate(c.PublishedDate)},{EscDate(c.CreatedAt)},{c.PublisherId},{c.FormatId},{seriesId},{genreId});");
        }
        sb.AppendLine("SET IDENTITY_INSERT Comics OFF;");
        sb.AppendLine();
        sb.AppendLine("-- ================================================");
        sb.AppendLine("-- Край на скрипта");
        sb.AppendLine("-- ================================================");

        var bytes = Encoding.UTF8.GetBytes(sb.ToString());
        return File(bytes, "application/octet-stream", $"ComicShopDb_seed_{DateTime.Now:yyyyMMdd}.sql");
    }

    public async Task<IActionResult> Index()
    {
        var viewModel = new AdminDashboardViewModel
        {
            TotalComics = await _db.Comics.CountAsync(),
            TotalOrders = await _db.Orders.CountAsync(),
            TotalUsers = await _db.Users.CountAsync(),
            TotalRevenue = await _db.Orders
                .Where(o => o.Status != OrderStatus.Cancelled)
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0,

            RecentOrders = await _db.Orders
                .Include(o => o.User)
                .OrderByDescending(o => o.CreatedAt)
                .Take(10)
                .ToListAsync(),

            TopComics = await _db.Comics
                .Include(c => c.Publisher)
                .Include(c => c.Format)
                .OrderByDescending(c => c.OrderItems.Count)
                .Take(5)
                .ToListAsync()
        };

        return View(viewModel);
    }
}
