namespace GeoGuide.Cms.Web;

/// <summary>Shows times and counts days as people in Vietnam do. The server itself runs in UTC.</summary>
public static class VietnamTime
{
    // Vietnam has no daylight saving time.
    private static readonly TimeSpan Offset = TimeSpan.FromHours(7);

    public static DateOnly Today => DateOnly.FromDateTime(DateTimeOffset.UtcNow.ToOffset(Offset).DateTime);

    /// <summary>The moment a day starts in Vietnam, in UTC because PostgreSQL only accepts UTC.</summary>
    public static DateTimeOffset StartOfDay(DateOnly day) =>
        new DateTimeOffset(day.ToDateTime(TimeOnly.MinValue), Offset).ToUniversalTime();

    public static string ToVietnamText(this DateTimeOffset time) =>
        time.ToOffset(Offset).ToString("dd/MM/yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
}
