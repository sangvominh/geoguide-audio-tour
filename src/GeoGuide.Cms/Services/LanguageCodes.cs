namespace GeoGuide.Cms.Services;

public static class LanguageCodes
{
    /// <summary>
    /// Reduces a language tag to its primary language, so "vi-VN" sent by the app matches "vi" in the database.
    /// </summary>
    public static string Normalize(string? languageCode, string fallback)
    {
        var primary = languageCode?.Trim().Split('-', '_')[0].ToLowerInvariant();
        return string.IsNullOrEmpty(primary) ? fallback : primary;
    }
}
