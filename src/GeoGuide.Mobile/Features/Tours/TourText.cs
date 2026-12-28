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

    public static string HowMuchTime => Pick("Bạn có bao nhiêu thời gian?", "How much time do you have?");
    public static string HowMuchTimeHint => Pick("App ghép một tour bắt đầu từ chỗ bạn đang đứng.", "The app makes a tour that starts where you are.");
    public static string PositionNeeded => Pick("App chưa biết rõ bạn đang ở đâu. Hãy bật vị trí, ra chỗ thoáng, đợi một chút rồi chọn lại.", "The app does not know exactly where you are yet. Turn on location, step into the open, wait a moment and choose again.");

    public static string Minutes(int minutes) => Pick($"{minutes} phút", $"{minutes} min");

    public static string BuiltTour(int minutes) => Pick($"Tour {minutes} phút của bạn", $"Your {minutes}-minute tour");

    public static string BuiltTourLength(int stops, int minutes) =>
        Pick($"{stops} điểm • khoảng {minutes} phút", $"{stops} stops • about {minutes} minutes");

    public static string BuiltTourTimes(int walking, string distance, int listening, int lookingAround) => Pick(
        $"Đi bộ {walking} phút (khoảng {distance}), nghe {listening} phút, dừng xem {lookingAround} phút.",
        $"{walking} min walking (about {distance}), {listening} min listening, {lookingAround} min looking around.");

    public static string NeedsMoreTime(int minutes, int enough) => Pick(
        $"{minutes} phút không đủ để đi từ đây tới hai địa điểm. Hãy chọn {enough} phút.",
        $"{minutes} minutes is not enough to reach two places from here. Choose {enough} minutes.");

    public static string TooFarForTour(string nearest, string distance) => Pick(
        $"Chỗ này quá xa hoặc bị sông chắn, không đi bộ kịp tới hai địa điểm. Nơi gần nhất là {nearest}, cách {distance} theo đường thẳng. Hãy tới gần hơn rồi chọn lại.",
        $"This is too far away, or across the river, to walk to two places in time. The nearest place is {nearest}, {distance} away in a straight line. Come closer and choose again.");

    public static string NextStop(int number, int count, string name) =>
        Pick($"Điểm tiếp theo {number}/{count}: {name}", $"Next stop {number}/{count}: {name}");

    public static string TourLength(int stops, string distance) =>
        Pick($"{stops} điểm • khoảng {distance}", $"{stops} stops • about {distance}");
}
