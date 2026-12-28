using System.Runtime.CompilerServices;
using GeoGuide.Cms.Data.Seed;
using GeoGuide.Shared;

namespace GeoGuide.Tests;

public class PhotoCatalogTests
{
    private static readonly string Folder = Path.Combine(RepositoryRoot(), "src/GeoGuide.Mobile/Resources/Raw/photos");

    private static IEnumerable<CatalogPhoto> Photos =>
        PhotoCatalog.All.SelectMany(entry => new[] { entry.Then, entry.Now }).OfType<CatalogPhoto>();

    [Fact]
    public void Every_entry_belongs_to_a_place()
    {
        var places = PoiSeedData.All.Select(poi => poi.Id).ToHashSet();
        Assert.All(PhotoCatalog.All, entry => Assert.Contains(entry.PoiId, places));
        Assert.Equal(PhotoCatalog.All.Count, PhotoCatalog.All.DistinctBy(entry => entry.PoiId).Count());
    }

    [Fact]
    public void Every_photo_ships_with_the_app_and_no_other_does()
    {
        Assert.Equal(Photos.Select(photo => photo.File).Order(), Directory.GetFiles(Folder).Select(Path.GetFileName).Order());
    }

    [Fact]
    public void Every_photo_has_a_credit_and_a_license_that_allows_reuse()
    {
        Assert.All(Photos, photo =>
        {
            Assert.NotEmpty(photo.Author);
            Assert.NotEmpty(photo.YearVi);
            Assert.NotEmpty(photo.YearEn);
            Assert.Contains(photo.License, new[] { "CC0", "CC BY 2.0" });
            Assert.StartsWith("https://creativecommons.org/", photo.LicenseUrl);
            Assert.StartsWith("https://", photo.SourceUrl);
        });
    }

    [Fact]
    public void Photos_that_are_compared_have_the_same_shape_and_a_text()
    {
        Assert.All(PhotoCatalog.All.Where(entry => entry is { Then: not null, Now: not null }), entry =>
        {
            Assert.Equal((entry.Then!.Width, entry.Then.Height), (entry.Now!.Width, entry.Now.Height));
            Assert.NotEmpty(entry.TextVi);
            Assert.NotEmpty(entry.TextEn);
        });
    }

    private static string RepositoryRoot([CallerFilePath] string file = "") =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(file)!, "../.."));
}
