using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.Photos;

/// <summary>The photos of a place that ship with the app, so they are there without a network.</summary>
public sealed record PlacePhotos(PlacePhoto? Then, PlacePhoto? Now)
{
    /// <summary>What to look for when comparing the two photos; empty when there is only one.</summary>
    public string Text { get; private init; } = string.Empty;

    /// <summary>Null when the app has no photo of this place.</summary>
    public static PlacePhotos? For(Guid poiId) => PhotoCatalog.For(poiId) is { } entry
        ? new PlacePhotos(PlacePhoto.From(entry.Then), PlacePhoto.From(entry.Now)) { Text = AppText.PhotoText(entry) }
        : null;
}

/// <summary>A photo with everything its license asks to show.</summary>
public sealed record PlacePhoto(ImageSource Source, double WidthPerHeight, string Year, string Credit, string LicenseUrl, string SourceUrl)
{
    public static PlacePhoto? From(CatalogPhoto? photo) => photo is null
        ? null
        : new PlacePhoto(
            ImageSource.FromStream(_ => FileSystem.OpenAppPackageFileAsync($"photos/{photo.File}")),
            (double)photo.Width / photo.Height,
            AppText.PhotoYear(photo),
            $"{AppText.PhotoYear(photo)}, {photo.Author}, {photo.License}",
            photo.LicenseUrl,
            photo.SourceUrl);
}
