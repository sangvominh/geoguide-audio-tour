using GeoGuide.Shared;

namespace GeoGuide.Mobile;

/// <summary>Interface text in the language the visitor chose.</summary>
public static class AppText
{
    public static string AutoPlay => Pick("Tự đọc khi đến gần", "Play when I am near");
    public static string Search => Pick("Tìm địa điểm", "Search places");
    public static string NoPlaces => Pick("Không có địa điểm phù hợp.", "No matching places.");
    public static string Loading => Pick("Đang tải địa điểm…", "Loading places…");
    public static string Offline => Pick("Chưa kết nối được máy chủ, đang dùng dữ liệu đã lưu.", "Cannot reach the server, using saved places.");
    public static string FindingLocation => Pick("Đang tìm vị trí của bạn…", "Finding your location…");
    public static string NeedPermission => Pick("Chạm vào đây để cho phép dùng vị trí.", "Tap here to allow location access.");
    public static string TurnOnGps => Pick("Hãy bật Vị trí trên điện thoại, rồi chạm vào đây.", "Turn on Location on your phone, then tap here.");
    public static string WeakGps => Pick("Tín hiệu GPS yếu, chưa thể tự đọc.", "Weak GPS signal, cannot play by itself yet.");
    public static string Ready => Pick("Chọn một địa điểm, hoặc đi tới gần để nghe.", "Choose a place, or walk near one to listen.");
    public static string Playing => Pick("Đang đọc", "Now playing");
    public static string ReadError => Pick("Không đọc được địa điểm này. Hãy thử lại.", "This place could not be read aloud. Please try again.");
    public static string ChooseLanguage => Pick("Ngôn ngữ", "Language");
    public static string Cancel => Pick("Hủy", "Cancel");
    public static string Listen => Pick("Nghe", "Listen");
    public static string Close => Pick("Đóng", "Close");

    public static string Scan => Pick("Quét QR", "Scan QR");
    public static string ScanHint => Pick("Đưa mã QR tại địa điểm vào khung.", "Point the camera at the QR code of the place.");
    public static string OtherCode => Pick("Đây không phải mã của GeoGuide. Hãy thử mã khác.", "This is not a GeoGuide code. Try another one.");
    public static string UnknownPlace => Pick("Địa điểm này không còn trong GeoGuide.", "This place is no longer in GeoGuide.");
    public static string PlaceNotSaved => Pick("Máy chưa lưu địa điểm này. Hãy kết nối mạng rồi quét lại.", "This place is not saved on your phone yet. Connect to the internet and scan again.");
    public static string NeedCamera => Pick("Hãy cho phép dùng máy ảnh để quét mã.", "Allow camera access to scan codes.");
    public static string OpenSettings => Pick("Mở Cài đặt", "Open Settings");

    public static string NoVoice(string languageCode) => languageCode == Languages.English
        ? Pick("Điện thoại chưa có giọng đọc tiếng Anh.", "This phone has no English voice.")
        : Pick("Điện thoại chưa có giọng đọc tiếng Việt.", "This phone has no Vietnamese voice.");

    public static string TapToDownloadVoice(string languageCode) =>
        $"{NoVoice(languageCode)} {Pick("Chạm để tải giọng.", "Tap to download it.")}";

    public static string HowToDownloadVoice(string languageCode) => languageCode == Languages.English
        ? Pick(
            "Khi có mạng, chọn English trong màn hình sắp mở, chạm biểu tượng tải về rồi quay lại GeoGuide. Trong lúc chờ, bạn vẫn có thể chạm vào từng địa điểm để đọc bằng chữ.",
            "While online, choose English on the next screen, tap the download icon, then come back to GeoGuide. Meanwhile you can tap a place to read its introduction.")
        : Pick(
            "Khi có mạng, chọn Tiếng Việt (Vietnamese) trong màn hình sắp mở, chạm biểu tượng tải về rồi quay lại GeoGuide. Trong lúc chờ, bạn vẫn có thể chạm vào từng địa điểm để đọc bằng chữ.",
            "While online, choose Vietnamese (Tiếng Việt) on the next screen, tap the download icon, then come back to GeoGuide. Meanwhile you can tap a place to read its introduction.");

    public static string Download => Pick("Tải giọng", "Download");

    public static string Nearest(string name, string distance) =>
        Pick($"Gần nhất: {name} ({distance})", $"Nearest: {name} ({distance})");

    private static string Pick(string vietnamese, string english) =>
        AppSettings.Language == Languages.English ? english : vietnamese;
}
