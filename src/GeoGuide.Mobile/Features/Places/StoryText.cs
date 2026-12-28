namespace GeoGuide.Mobile;

/// <summary>Interface text about stories.</summary>
public static partial class AppText
{
    public static string Introduction => Pick("Giới thiệu", "Introduction");
    public static string ListenToAll => Pick("Nghe tất cả", "Listen to all");
    public static string ListenOn => Pick("Nghe tiếp", "Keep listening");
    public static string PreviousStory => Pick("Chuyện trước", "Previous story");
    public static string NextStory => Pick("Chuyện sau", "Next story");
    public static string Heard => Pick("Đã nghe", "Heard");

    public static string StoryNumber(int number, int count) => Pick($"Chuyện {number}/{count}", $"Story {number} of {count}");
    public static string StoryLength(int minutes) => Pick($"Khoảng {minutes} phút", $"About {minutes} min");
    public static string StoriesHeard(int heard, int count) => Pick($"{heard}/{count} chuyện", $"{heard} of {count} stories");
}
