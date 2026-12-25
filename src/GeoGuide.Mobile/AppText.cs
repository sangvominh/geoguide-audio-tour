using GeoGuide.Shared;

namespace GeoGuide.Mobile;

/// <summary>Interface text in the language the visitor chose.</summary>
public static class AppText
{
    public static string AutoPlay => Pick("Tự đọc khi đến gần", "Play when I am near");
    public static string Search => Pick("Tìm địa điểm", "Search places");
    public static string NoPlaces => Pick("Không có địa điểm phù hợp.", "No matching places.");
    public static string NoInternet => Pick("Không có mạng. Bạn vẫn nghe được các địa điểm đã lưu, chỉ hình bản đồ có thể bị trống.", "No internet. You can still listen to the saved places; only the map picture may be empty.");
    public static string ServerUnreachable => Pick("Chưa cập nhật được địa điểm mới. Bạn vẫn nghe được các địa điểm đã lưu.", "New places could not be loaded. You can still listen to the saved ones.");
    public static string Retry => Pick("Thử lại", "Retry");
    public static string FindingLocation => Pick("Đang tìm vị trí của bạn…", "Finding your location…");
    public static string NeedPermission => Pick("App chưa được phép dùng vị trí nên không biết bạn đang ở gần đâu.", "Without location access, the app cannot tell which place is near you.");
    public static string Allow => Pick("Cho phép", "Allow");
    public static string GpsIsOff => Pick("Vị trí trên điện thoại đang tắt. Hãy bật để app tự đọc khi bạn đến gần.", "Location is off on this phone. Turn it on to hear places as you walk near them.");
    public static string TurnOn => Pick("Bật", "Turn on");
    public static string UnknownLocation => Pick("Chưa biết vị trí của bạn", "Your location is unknown");
    public static string YouAreHere => Pick("Bạn đang ở đây", "You are here");
    public static string WeakGps => Pick("Tín hiệu GPS yếu, chưa thể tự đọc.", "Weak GPS signal, cannot play by itself yet.");
    public static string AutoPlayOn => Pick("Cứ đi, không cần bấm gì. Màn hình sẽ luôn sáng.", "Just walk, no need to tap. The screen stays on.");
    public static string AutoPlayOff => Pick("Đang tắt. Bấm nút cam ở từng địa điểm để nghe.", "Off. Tap the orange button of a place to listen.");
    public static string Playing => Pick("Đang đọc", "Now playing");
    public static string ReadError => Pick("Không đọc được địa điểm này. Hãy thử lại.", "This place could not be read aloud. Please try again.");
    public static string ChooseLanguage => Pick("Ngôn ngữ", "Language");
    public static string Cancel => Pick("Hủy", "Cancel");
    public static string Listen => Pick("Nghe", "Listen");
    public static string Stop => Pick("Dừng", "Stop");
    public static string Back => Pick("Quay lại", "Back");
    public static string MyLocation => Pick("Về vị trí của tôi", "Go to my location");

    public static string NoVoice(string languageCode) => languageCode == Languages.English
        ? Pick("Điện thoại chưa có giọng đọc tiếng Anh. Hãy tải giọng đọc trong Cài đặt.", "This phone has no English voice. Install one in Settings.")
        : Pick("Điện thoại chưa có giọng đọc tiếng Việt. Hãy tải giọng đọc trong Cài đặt.", "This phone has no Vietnamese voice. Install one in Settings.");

    public static string Nearest(string name, string distance) =>
        Pick($"Gần nhất: {name} ({distance})", $"Nearest: {name} ({distance})");

    private static string Pick(string vietnamese, string english) =>
        AppSettings.Language == Languages.English ? english : vietnamese;
}
