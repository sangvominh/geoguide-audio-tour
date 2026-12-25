namespace GeoGuide.Shared;

/// <summary>The address inside the QR code of a place. The server prints it and the app recognizes it.</summary>
public static class PlaceLink
{
    /// <summary>First part of the web address: https://server/p/{id}.</summary>
    public const string WebPath = "p";

    /// <summary>Opens the app from the web page: geoguide://p/{id}.</summary>
    public const string AppScheme = "geoguide";

    public static string PathFor(Guid poiId) => $"/{WebPath}/{poiId:N}";

    /// <summary>
    /// Returns the place a scanned text or an opened link points to, or null when it is not a GeoGuide code.
    /// The server name is not checked, so printed codes keep working in the app when the server moves.
    /// </summary>
    public static Guid? Parse(string? text)
    {
        if (!Uri.TryCreate(text?.Trim(), UriKind.Absolute, out var uri))
        {
            return null;
        }

        var path = uri.Scheme switch
        {
            "http" or "https" => uri.AbsolutePath,
            AppScheme => $"/{uri.Host}{uri.AbsolutePath}",
            _ => string.Empty
        };

        return path.Trim('/').Split('/') is [WebPath, var id] && Guid.TryParse(id, out var poiId) ? poiId : null;
    }
}
