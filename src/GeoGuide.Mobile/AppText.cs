using GeoGuide.Shared;

namespace GeoGuide.Mobile;

/// <summary>Interface text in the language the visitor chose.</summary>
public static partial class AppText
{
    public static string AutoPlay => Pick("Tự đọc khi đến gần", "Play when I am near");
    public static string AllPlaces => Pick("Tất cả các nơi", "All places");
    public static string LoadingPlaces => Pick("Đang mở các câu chuyện…", "Opening the stories…");
    public static string SeeAll => Pick("Xem tất cả", "See all");
    public static string StoryCount(int count) => Pick($"{count} chuyện", count == 1 ? "1 story" : $"{count} stories");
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
    public static string AutoPlayOn => Pick("Cứ đi, không cần bấm gì.", "Just walk, no need to tap.");
    public static string ScreenCanBeOff => Pick("Bạn có thể tắt màn hình và cất điện thoại.", "You can turn off the screen and put the phone away.");
    public static string AutoPlayOff => Pick("Đang tắt. Bấm nút cam ở từng địa điểm để nghe.", "Off. Tap the orange button of a place to listen.");
    public static string Playing => Pick("Đang đọc", "Now playing");
    public static string ReadError => Pick("Không đọc được địa điểm này. Hãy thử lại.", "This place could not be read aloud. Please try again.");
    public static string ChooseLanguage => Pick("Ngôn ngữ", "Language");
    public static string Cancel => Pick("Hủy", "Cancel");
    public static string Listen => Pick("Nghe", "Listen");
    public static string Close => Pick("Đóng", "Close");
    public static string Stop => Pick("Dừng", "Stop");
    public static string Back => Pick("Quay lại", "Back");
    public static string MyLocation => Pick("Về vị trí của tôi", "Go to my location");

    public static string Sources => Pick("Nguồn", "Sources");
    public static string OpensInBrowser => Pick("Mở trang nguồn trong trình duyệt", "Opens the source in the browser");

    public static string SourceDetails(SourceDto source)
    {
        var day = source.AccessedOn.ToString("dd'/'MM'/'yyyy");
        return source.Use == SourceUses.Location
            ? Pick($"Vị trí, xem ngày {day}", $"Position, read on {day}")
            : Pick($"Nội dung, xem ngày {day}", $"Text, read on {day}");
    }

    public static string NoVoice(string languageCode) => languageCode == Languages.English
        ? Pick("Điện thoại chưa có giọng đọc tiếng Anh.", "This phone has no English voice.")
        : Pick("Điện thoại chưa có giọng đọc tiếng Việt.", "This phone has no Vietnamese voice.");

    public static string HowToDownloadVoice(string languageCode) => DeviceInfo.Platform == DevicePlatform.iOS
        ? Pick(
            $"Khi có mạng, mở Cài đặt > Trợ năng > Đọc & Nói > Giọng nói, chọn {(languageCode == Languages.English ? "Tiếng Anh" : "Tiếng Việt")} rồi tải một giọng. Sau đó quay lại GeoGuide.",
            $"While online, open Settings > Accessibility > Read & Speak > Voices, choose {(languageCode == Languages.English ? "English" : "Vietnamese")} and download a voice. Then come back to GeoGuide.")
        : languageCode == Languages.English
        ? Pick(
            "Khi có mạng, chọn English trong màn hình sắp mở, chạm biểu tượng tải về rồi quay lại GeoGuide. Trong lúc chờ, bạn vẫn có thể chạm vào từng địa điểm để đọc bằng chữ.",
            "While online, choose English on the next screen, tap the download icon, then come back to GeoGuide. Meanwhile you can tap a place to read its introduction.")
        : Pick(
            "Khi có mạng, chọn Tiếng Việt (Vietnamese) trong màn hình sắp mở, chạm biểu tượng tải về rồi quay lại GeoGuide. Trong lúc chờ, bạn vẫn có thể chạm vào từng địa điểm để đọc bằng chữ.",
            "While online, choose Vietnamese (Tiếng Việt) on the next screen, tap the download icon, then come back to GeoGuide. Meanwhile you can tap a place to read its introduction.");

    public static string Download => Pick("Tải giọng", "Download");

    public static string Nearest(string name, string distance) =>
        Pick($"Gần nhất: {name} ({distance})", $"Nearest: {name} ({distance})");

    public static string Category(string label) => AppSettings.Language == Languages.English ? EnglishNames.OfCategory(label) : label;

    private static string Pick(string vietnamese, string english) =>
        AppSettings.Language == Languages.English ? english : vietnamese;
}
