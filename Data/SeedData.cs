using ComicShop.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ComicShop.Data;

public static class SeedData
{
    public static async Task Initialize(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        await db.Database.MigrateAsync();

        // Seed Roles
        foreach (var role in new[] { "Admin", "User" })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // Seed Admin user
        if (await userManager.FindByEmailAsync("admin@comicshop.com") == null)
        {
            var admin = new ApplicationUser
            {
                UserName = "admin@comicshop.com",
                Email = "admin@comicshop.com",
                FirstName = "Admin",
                LastName = "User",
                EmailConfirmed = true,
                CreatedAt = DateTime.UtcNow
            };
            var result = await userManager.CreateAsync(admin, "Admin@123456");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, "Admin");
        }

        // Seed Publishers
        if (!await db.Publishers.AnyAsync())
        {
            var publishers = new List<Publisher>
            {
                new() { Name = "Marvel", Description = "Marvel Comics" },
                new() { Name = "DC", Description = "DC Comics" },
                new() { Name = "Image", Description = "Image Comics" },
                new() { Name = "Dark Horse", Description = "Dark Horse Comics" },
                new() { Name = "IDW", Description = "IDW Publishing" }
            };
            db.Publishers.AddRange(publishers);
            await db.SaveChangesAsync();
        }

        // Seed Formats
        if (!await db.Formats.AnyAsync())
        {
            var formats = new List<Format>
            {
                new() { Name = "Comic Book", Description = "Single issue comic book" },
                new() { Name = "Trade Paperback", Description = "Collected edition in softcover" },
                new() { Name = "Hardcover", Description = "Collected edition in hardcover" },
                new() { Name = "Omnibus", Description = "Large collected edition, hardcover" }
            };
            db.Formats.AddRange(formats);
            await db.SaveChangesAsync();
        }

        // Seed Genres
        if (!await db.Genres.AnyAsync())
        {
            var genres = new List<Genre>
            {
                new() { Name = "Superhero" },
                new() { Name = "Action" },
                new() { Name = "Horror" },
                new() { Name = "Sci-Fi" },
                new() { Name = "Fantasy" }
            };
            db.Genres.AddRange(genres);
            await db.SaveChangesAsync();
        }

        // Seed Series
        if (!await db.Series.AnyAsync())
        {
            var marvel = await db.Publishers.FirstAsync(p => p.Name == "Marvel");
            var dc = await db.Publishers.FirstAsync(p => p.Name == "DC");
            var image = await db.Publishers.FirstAsync(p => p.Name == "Image Comics");

            var seriesList = new List<Series>
            {
                new() { Name = "Spider-Man", PublisherId = marvel.Id },
                new() { Name = "X-Men", PublisherId = marvel.Id },
                new() { Name = "Batman", PublisherId = dc.Id },
                new() { Name = "Superman", PublisherId = dc.Id },
                new() { Name = "Invincible", PublisherId = image.Id }
            };
            db.Series.AddRange(seriesList);
            await db.SaveChangesAsync();
        }

        // Seed Comics
        if (!await db.Comics.AnyAsync())
        {
            var marvel = await db.Publishers.FirstAsync(p => p.Name == "Marvel");
            var dc = await db.Publishers.FirstAsync(p => p.Name == "DC");
            var image = await db.Publishers.FirstAsync(p => p.Name == "Image Comics");
            var darkHorse = await db.Publishers.FirstAsync(p => p.Name == "Dark Horse");

            var tpb = await db.Formats.FirstAsync(f => f.Name == "Trade Paperback");
            var omnibus = await db.Formats.FirstAsync(f => f.Name == "Omnibus");
            var hc = await db.Formats.FirstAsync(f => f.Name == "Hardcover");
            var cb = await db.Formats.FirstAsync(f => f.Name == "Comic Book");

            var superhero = await db.Genres.FirstAsync(g => g.Name == "Superhero");
            var action = await db.Genres.FirstAsync(g => g.Name == "Action");

            var spidey = await db.Series.FirstAsync(s => s.Name == "Spider-Man");
            var batman = await db.Series.FirstAsync(s => s.Name == "Batman");
            var invincible = await db.Series.FirstAsync(s => s.Name == "Invincible");

            var comics = new List<Comic>
            {
                new()
                {
                    Title = "The Amazing Spider-Man Omnibus Vol. 1",
                    Description = "The complete early Spider-Man adventures by Stan Lee and Steve Ditko.",
                    Price = 89.99m,
                    Stock = 5,
                    PublisherId = marvel.Id,
                    FormatId = omnibus.Id,
                    SeriesId = spidey.Id,
                    GenreId = superhero.Id,
                    ISBN = "978-0785185413"
                },
                new()
                {
                    Title = "Spider-Man: Kraven's Last Hunt",
                    Description = "One of the greatest Spider-Man stories ever told.",
                    Price = 19.99m,
                    SalePrice = 14.99m,
                    IsOnSale = true,
                    Stock = 12,
                    PublisherId = marvel.Id,
                    FormatId = tpb.Id,
                    SeriesId = spidey.Id,
                    GenreId = superhero.Id,
                    ISBN = "978-0785185419"
                },
                new()
                {
                    Title = "Batman: The Long Halloween",
                    Description = "A 13-issue limited series following Batman's early career.",
                    Price = 24.99m,
                    Stock = 8,
                    PublisherId = dc.Id,
                    FormatId = hc.Id,
                    SeriesId = batman.Id,
                    GenreId = superhero.Id,
                    ISBN = "978-1401232597"
                },
                new()
                {
                    Title = "Batman: Year One",
                    Description = "Frank Miller's iconic retelling of Batman's origin.",
                    Price = 14.99m,
                    Stock = 20,
                    PublisherId = dc.Id,
                    FormatId = tpb.Id,
                    SeriesId = batman.Id,
                    GenreId = superhero.Id,
                    ISBN = "978-1401207526"
                },
                new()
                {
                    Title = "Invincible Omnibus Vol. 1",
                    Description = "The complete first chapter of Robert Kirkman's Invincible.",
                    Price = 99.99m,
                    Stock = 3,
                    PublisherId = image.Id,
                    FormatId = omnibus.Id,
                    SeriesId = invincible.Id,
                    GenreId = superhero.Id,
                    ISBN = "978-1607065111"
                },
                new()
                {
                    Title = "Hellboy Omnibus Vol. 1: Seed of Destruction",
                    Description = "Mike Mignola's complete Hellboy saga begins here.",
                    Price = 24.99m,
                    SalePrice = 19.99m,
                    IsOnSale = true,
                    Stock = 7,
                    PublisherId = darkHorse.Id,
                    FormatId = omnibus.Id,
                    GenreId = action.Id,
                    ISBN = "978-1506706009"
                }
            };
            db.Comics.AddRange(comics);
            await db.SaveChangesAsync();
        }
    }
}
