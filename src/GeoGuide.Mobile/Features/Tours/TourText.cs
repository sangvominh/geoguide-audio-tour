using System.Globalization;
using GeoGuide.Mobile.Features.Map;
using GeoGuide.Shared;

namespace GeoGuide.Mobile;

/// <summary>Interface text about tours.</summary>
public static partial class AppText
{
    public static string Tours => Pick("Tour đi bộ", "Walking tours");
    public static string StartTour => Pick("Bắt đầu", "Start");
    public static string EndTour => Pick("Kết thúc", "End");
    public static string ListenFromHere => Pick("Nghe cả tour từ đây", "Hear the whole tour from here");
    public static string HearDirectionAgain => Pick("Nghe lại chỉ đường", "Hear the direction again");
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
        $"Chỗ này quá xa hoặc bị sông chắn, không đi bộ kịp tới hai địa điểm. Nơi gần nhất là {nearest}, cách {distance} theo đường thẳng. Hãy tới gần hơn rồi chọn lại, hoặc bắt đầu một tour bên dưới và nghe ngay từ đây.",
        $"This is too far away, or across the river, to walk to two places in time. The nearest place is {nearest}, {distance} away in a straight line. Come closer and choose again, or start a tour below and hear it from here.");

    public static string NextStop(int number, int count, string name) =>
        Pick($"Điểm tiếp theo {number}/{count}: {name}", $"Next stop {number}/{count}: {name}");

    public static string TourLength(int stops, string distance) =>
        Pick($"{stops} điểm • khoảng {distance}", $"{stops} stops • about {distance}");

    public static string FirstStopHere => Pick("Bạn đang ở điểm đầu tiên", "You are at the first stop");
    public static string FirstStopAway(string distance) => Pick($"Điểm đầu tiên cách bạn {distance}", $"The first stop is {distance} away");

    /// <summary>What the app says aloud between two stops.</summary>
    public static string Spoken(TourCue cue)
    {
        var name = cue.Stop.Name;
        var distance = SpokenDistance(cue.Meters);
        var direction = SpokenDirection(cue.Direction);
        return cue.Kind switch
        {
            TourCueKind.Finished => TourFinished,
            TourCueKind.Near when cue.Side is { } side => Pick(
                $"Sắp tới {name}, ở bên {(side == TurnSide.Left ? "trái" : "phải")} bạn, còn khoảng {distance}.",
                $"You are almost at {name}, on your {(side == TurnSide.Left ? "left" : "right")}, about {distance} to go."),
            TourCueKind.Near => Pick($"Sắp tới {name}, còn khoảng {distance}.", $"You are almost at {name}, about {distance} to go."),
            TourCueKind.Turn => SpokenTurn(cue.Turn!, cue.Way!),
            TourCueKind.Away when cue.Way is { } way => Pick(
                $"Bạn đi lệch đường rồi. {SpokenWay(way)} {name} còn cách khoảng {distance}.",
                $"You have left the way. {SpokenWay(way)} {name} is about {distance} from here."),
            TourCueKind.Next when cue.Way is { } way => Pick(
                $"Điểm tiếp theo là {name}, đi bộ khoảng {distance}. {SpokenWay(way)}",
                $"The next stop is {name}, a walk of about {distance}. {SpokenWay(way)}"),
            TourCueKind.Away => Pick(
                $"Bạn đang đi xa dần. {name} ở phía {direction}, cách khoảng {distance}.",
                $"You are walking away. {name} is to the {direction}, about {distance} from here."),
            _ => Pick(
                $"Điểm tiếp theo là {name}, ở phía {direction}, cách khoảng {distance}.",
                $"The next stop is {name}, to the {direction}, about {distance} from here.")
        };
    }

    /// <summary>The next turn, on screen.</summary>
    public static string OnScreen(WayAhead way) => way.Turn is { } turn
        ? Pick($"{PoiListItem.FormatDistance(way.Meters)} nữa, {TurnInto(turn)}", $"In {PoiListItem.FormatDistance(way.Meters)}, {TurnInto(turn)}")
        : way.Street.Length > 0
            ? Pick($"Đi thẳng {StreetName(way.Street)}", $"Straight on along {StreetName(way.Street)}")
            : Pick("Đi thẳng", "Straight on");

    /// <summary>Which street to follow, how far, and what comes then.</summary>
    private static string SpokenWay(WayAhead way)
    {
        var street = way.Street.Length > 0
            ? Pick($"Đi theo {StreetName(way.Street)} về phía {SpokenDirection(way.Direction)}", $"Follow {StreetName(way.Street)} to the {SpokenDirection(way.Direction)}")
            : Pick($"Đi về phía {SpokenDirection(way.Direction)}", $"Walk to the {SpokenDirection(way.Direction)}");
        return way.Turn is { } turn
            ? Pick($"{street} khoảng {SpokenDistance(way.Meters)}, rồi {TurnInto(turn)}.", $"{street} for about {SpokenDistance(way.Meters)}, then {TurnInto(turn)}.")
            : $"{street}.";
    }

    private static string SpokenTurn(Turn turn, WayAhead after)
    {
        var now = TurnInto(turn);
        now = char.ToUpper(now[0], CultureInfo.CurrentCulture) + now[1..];
        return after.Turn is { } following && after.Meters <= 2 * TourDirections.TurnMeters
            ? Pick($"{now}, rồi {TurnInto(following)} ngay.", $"{now}, then at once {TurnInto(following)}.")
            : Pick($"{now}, rồi đi khoảng {SpokenDistance(after.Meters)}.", $"{now}, then walk about {SpokenDistance(after.Meters)}.");
    }

    private static string TurnInto(Turn turn)
    {
        var side = turn.Side switch
        {
            TurnSide.Left => Pick("rẽ trái", "turn left"),
            TurnSide.Right => Pick("rẽ phải", "turn right"),
            TurnSide.SlightLeft => Pick("đi chếch sang trái", "bear left"),
            TurnSide.SlightRight => Pick("đi chếch sang phải", "bear right"),
            _ => Pick("quay ngược lại", "turn back")
        };
        var street = turn.Street.Length == 0
            ? string.Empty
            : turn.IsSameStreet
                ? Pick($", đi tiếp {StreetName(turn.Street)}", $" and stay on {StreetName(turn.Street)}")
                : Pick($" vào {StreetName(turn.Street)}", $" into {StreetName(turn.Street)}");
        return turn.IsRoundabout
            ? Pick($"qua vòng xoay {side}{street}", $"at the roundabout {side}{street}")
            : side + street;
    }

    /// <summary>Most names on the map leave out the word for street; alleys, bridges and squares carry their own.</summary>
    private static string StreetName(string name)
    {
        string[] complete = ["Hẻm", "Đường", "Cầu", "Đại", "Công", "Vòng"];
        return complete.Contains(name.Split(' ')[0], StringComparer.CurrentCultureIgnoreCase)
            ? char.ToLower(name[0], CultureInfo.CurrentCulture) + name[1..]
            : Pick($"đường {name}", $"{name} Street");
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
