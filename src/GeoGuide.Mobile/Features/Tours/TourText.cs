namespace GeoGuide.Mobile;

/// <summary>Interface text about tours.</summary>
public static partial class AppText
{
    public static string Tours => Pick("Tour đi bộ", "Walking tours");
    public static string StartTour => Pick("Bắt đầu", "Start");
    public static string EndTour => Pick("Kết thúc", "End");
    public static string SkipStop => Pick("Bỏ qua", "Skip");
    public static string Visited => Pick("Đã qua", "Visited");
    public static string EndTourQuestion => Pick("Kết thúc tour khi chưa đi hết?", "End the tour before the last stop?");
    public static string TourFinished => Pick("Bạn đã đi hết tour.", "You have finished the tour.");

    public static string NextStop(int number, int count, string name) =>
        Pick($"Điểm tiếp theo {number}/{count}: {name}", $"Next stop {number}/{count}: {name}");

    public static string TourLength(int stops, string distance) =>
        Pick($"{stops} điểm • khoảng {distance}", $"{stops} stops • about {distance}");
}
