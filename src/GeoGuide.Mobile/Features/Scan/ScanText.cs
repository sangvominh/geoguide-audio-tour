namespace GeoGuide.Mobile;

/// <summary>Texts for scanning QR codes.</summary>
public static partial class AppText
{
    public static string Scan => Pick("Quét QR", "Scan QR");
    public static string ScanHint => Pick("Đưa mã QR tại địa điểm vào khung.", "Point the camera at the QR code of the place.");
    public static string OtherCode => Pick("Đây không phải mã của GeoGuide. Hãy thử mã khác.", "This is not a GeoGuide code. Try another one.");
    public static string FindingPlace => Pick("Đang tìm địa điểm này…", "Looking for this place…");
    public static string UnknownPlace => Pick("Địa điểm này không còn trong GeoGuide.", "This place is no longer in GeoGuide.");
    public static string PlaceNotSaved => Pick("Máy chưa lưu địa điểm này. Hãy kết nối mạng rồi quét lại.", "This place is not saved on your phone yet. Connect to the internet and scan again.");
    public static string NeedCamera => Pick("Hãy cho phép dùng máy ảnh để quét mã.", "Allow camera access to scan codes.");
    public static string OpenSettings => Pick("Mở Cài đặt", "Open Settings");
}
