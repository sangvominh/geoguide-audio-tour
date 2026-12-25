namespace GeoGuide.Shared;

public static class Languages
{
    public const string Vietnamese = "vi";
    public const string English = "en";

    /// <summary>Reduces a language tag to its primary language, so "vi-VN" becomes "vi".</summary>
    public static string Normalize(string? languageCode)
    {
        var primary = languageCode?.Trim().Split('-', '_')[0].ToLowerInvariant();
        return string.IsNullOrEmpty(primary) ? Vietnamese : primary;
    }
}
