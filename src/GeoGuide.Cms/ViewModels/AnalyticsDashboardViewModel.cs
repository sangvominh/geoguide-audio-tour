namespace GeoGuide.Cms.ViewModels;

public class AnalyticsDashboardViewModel
{
    public DateTimeOffset StartDate { get; init; }
    public DateTimeOffset EndDate { get; init; }
    public string StartDateInput { get; init; } = string.Empty;
    public string EndDateInput { get; init; } = string.Empty;

    public int TotalUsers { get; init; }
    public int TotalListens { get; init; }
    public int AverageDurationSeconds { get; init; }

    public IReadOnlyList<AnalyticsTopPoiRow> TopPois { get; init; } = [];
}

public class AnalyticsTopPoiRow
{
    public Guid PoiId { get; init; }
    public string Name { get; init; } = string.Empty;
    public int ListenCount { get; init; }
    public int AverageDurationSeconds { get; init; }
}
