namespace GeoGuide.Mobile;

/// <summary>Text of the first screens. The very first one is in both languages and stands in its XAML.</summary>
public static partial class AppText
{
    public static string FirstStory => Pick("Chuyện đầu tiên của bạn", "Your first story");
    public static string ReadInstead => Pick("Điện thoại chưa có giọng đọc này. Bạn đọc chuyện bằng chữ nhé.", "This phone has no voice for it yet. You can read the story here.");
    public static string ListenAgain => Pick("Nghe lại", "Listen again");
    public static string Continue => Pick("Tiếp tục", "Continue");
    public static string WalkTitle => Pick("Tới nơi, app tự kể", "Get there, and the story starts");
    public static string WalkText => Pick("Cất điện thoại vào túi và cứ đi. Đến gần một nơi có chuyện, bạn sẽ nghe thấy.", "Just walk. When you come near a place with a story, you will hear it.");
    public static string LocationPrivacy => Pick("Để làm vậy, app cần biết vị trí của bạn. Vị trí không được gửi lên máy chủ của GeoGuide.", "For that, the app needs your location. It is not sent to the GeoGuide server.");
    public static string AllowLocation => Pick("Cho phép dùng vị trí", "Allow location");
    public static string StartWalking => Pick("Bắt đầu đi", "Start walking");
    public static string ListenAtHome => Pick("Để sau, tôi nghe ở nhà", "Later, I am listening at home");
}
