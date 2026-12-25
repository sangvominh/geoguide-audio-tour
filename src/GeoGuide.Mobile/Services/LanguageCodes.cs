namespace MauiApp1.Services;

internal static class LanguageCodes
{
    /// <summary>
    /// Compares primary languages only, so the app's "vi-VN" matches the server's "vi".
    /// </summary>
    public static bool SameLanguage(string? left, string? right) =>
        string.Equals(Primary(left), Primary(right), StringComparison.OrdinalIgnoreCase);

    private static string Primary(string? languageCode) =>
        (languageCode ?? string.Empty).Trim().Split('-', '_')[0];
}
