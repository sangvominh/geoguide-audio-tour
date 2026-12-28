using System.Globalization;

namespace GeoGuide.Mobile;

/// <summary>Interface text about stamps.</summary>
public static partial class AppText
{
    public static string Journal => Pick("Sổ hành trình", "Travel journal");
    public static string NewStamp => Pick("Bạn vừa nhận con dấu", "You earned a stamp");
    public static string HeardOnSite => Pick("Nghe tại nơi", "Heard on site");
    public static string HeardFromAfar => Pick("Nghe từ xa", "Heard from afar");
    public static string NotHeardYet => Pick("Chưa có", "Not yet");
    public static string JournalHint => Pick(
        "Nghe hết lời giới thiệu của một nơi để nhận con dấu của nơi đó. Nghe lại khi đứng tại nơi, con dấu sẽ được đóng mới.",
        "Hear the whole introduction of a place to earn its stamp. Hear it again while standing there and it is stamped anew.");

    public static string StampCount(int earned, int all) =>
        Pick($"{earned}/{all} con dấu", $"{earned} of {all} stamps");

    public static string StampDate(DateTimeOffset date) =>
        date.ToLocalTime().ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
}
