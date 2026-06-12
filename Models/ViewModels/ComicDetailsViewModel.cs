using ComicShop.Models;

namespace ComicShop.Models.ViewModels;

public class ComicDetailsViewModel
{
    public Comic Comic { get; set; } = null!;
    public IEnumerable<Review> Reviews { get; set; } = new List<Review>();
    public double AverageRating { get; set; }
    public bool IsInWishlist { get; set; }
    public bool UserHasReviewed { get; set; }

    // For new review form
    public int NewRating { get; set; }
    public string? NewComment { get; set; }
}
