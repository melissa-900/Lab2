using Lab1Api.Entities;

namespace Lab1Api.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext context)
    {
        var gsc = new Studio { Name = "GSC Game World", Country = "Ukraine", FoundedYear = 1995 };
        var fourA = new Studio { Name = "4A Games", Country = "Ukraine", FoundedYear = 2006 };
        var ubiMontreal = new Studio { Name = "Ubisoft Montreal", Country = "Canada", FoundedYear = 1997 };
        var ubiKyiv = new Studio { Name = "Ubisoft Kyiv", Country = "Ukraine", FoundedYear = 2008 };

        var fps = new Tag { Name = "FPS", Category = "Genre" };
        var postApoc = new Tag { Name = "Post-Apocalyptic", Category = "Theme" };
        var atmospheric = new Tag { Name = "Atmospheric", Category = "User Tag" };
        var openWorld = new Tag { Name = "Open World", Category = "User Tag" };
        var storyRich = new Tag { Name = "Story Rich", Category = "User Tag" };
        var coop = new Tag { Name = "Co-op", Category = "Feature" };

        var games = new List<Game>
        {
            new()
            {
                Title = "S.T.A.L.K.E.R.: Shadow of Chernobyl",
                ReleaseYear = 2007,
                Rating = 8.8,
                Studios = [gsc],
                Tags = [fps, postApoc, atmospheric]
            },
            new()
            {
                Title = "Metro 2033",
                ReleaseYear = 2010,
                Rating = 8.6,
                Studios = [fourA],
                Tags = [fps, postApoc, atmospheric, storyRich]
            },
            new()
            {
                Title = "Far Cry 5",
                ReleaseYear = 2018,
                Rating = 8.2,
                Studios = [ubiMontreal, ubiKyiv],
                Tags = [fps, openWorld, coop]
            }
        };

        context.Studios.AddRange(gsc, fourA, ubiMontreal, ubiKyiv);
        context.Tags.AddRange(fps, postApoc, atmospheric, openWorld, storyRich, coop);
        context.Games.AddRange(games);

        await context.SaveChangesAsync();
    }
}