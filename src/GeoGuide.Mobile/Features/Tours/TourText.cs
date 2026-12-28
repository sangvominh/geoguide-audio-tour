using System.Globalization;
using GeoGuide.Shared;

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

    /// <summary>What the app says aloud between two stops.</summary>
    public static string Spoken(TourCue cue)
    {
        var name = cue.Stop.Name;
        var distance = SpokenDistance(cue.Meters);
        var direction = SpokenDirection(cue.Direction);
        return cue.Kind switch
        {
            TourCueKind.Finished => TourFinished,
            TourCueKind.Near => Pick($"Sắp tới {name}, còn khoảng {distance}.", $"You are almost at {name}, about {distance} to go."),
            TourCueKind.Away => Pick(
                $"Bạn đang đi xa dần. {name} ở phía {direction}, cách khoảng {distance}.",
                $"You are walking away. {name} is to the {direction}, about {distance} from here."),
            _ => Pick(
                $"Điểm tiếp theo là {name}, ở phía {direction}, cách khoảng {distance}.",
                $"The next stop is {name}, to the {direction}, about {distance} from here.")
        };
    }

    // Written out, because voices read "m" and "km" in different ways.
    private static string SpokenDistance(double meters)
    {
        if (meters < 975)
        {
            var step = meters < 95 ? 10 : 50;
            var rounded = Math.Max(step, Math.Round(meters / step) * step);
            return Pick($"{rounded} mét", $"{rounded} meters");
        }

        var kilometers = Math.Round(meters / 1000, 1);
        return Pick(
            $"{kilometers.ToString("0.#", CultureInfo.GetCultureInfo("vi-VN"))} ki lô mét",
            $"{kilometers.ToString("0.#", CultureInfo.InvariantCulture)} {(kilometers == 1 ? "kilometer" : "kilometers")}");
    }

    private static string SpokenDirection(CompassDirection direction) => direction switch
    {
        CompassDirection.North => Pick("bắc", "north"),
        CompassDirection.NorthEast => Pick("đông bắc", "northeast"),
        CompassDirection.East => Pick("đông", "east"),
        CompassDirection.SouthEast => Pick("đông nam", "southeast"),
        CompassDirection.South => Pick("nam", "south"),
        CompassDirection.SouthWest => Pick("tây nam", "southwest"),
        CompassDirection.West => Pick("tây", "west"),
        _ => Pick("tây bắc", "northwest")
    };
}
