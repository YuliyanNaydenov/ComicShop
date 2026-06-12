using ComicShop.Models;

namespace ComicShop.Models.ViewModels;

public class ComicCatalogViewModel
{
    public IEnumerable<Comic> Comics { get; set; } = new List<Comic>();
    public IEnumerable<Publisher> Publishers { get; set; } = new List<Publisher>();
    public IEnumerable<Format> Formats { get; set; } = new List<Format>();
    public IEnumerable<Genre> Genres { get; set; } = new List<Genre>();

    // Filters
    public string? SearchTerm { get; set; }
    public int? PublisherId { get; set; }
    public int? FormatId { get; set; }
    public int? GenreId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public bool OnSaleOnly { get; set; } = false;

    // Pagination
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; }
    public int PageSize { get; set; } = 12;
}
