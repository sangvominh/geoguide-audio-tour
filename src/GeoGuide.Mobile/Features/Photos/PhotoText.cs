using GeoGuide.Shared;

namespace GeoGuide.Mobile;

/// <summary>Interface text about old and recent photos.</summary>
public static partial class AppText
{
    public static string ComparePhotos => Pick("So ảnh xưa và nay", "Compare then and now");
    public static string DragToCompare => Pick("Kéo để so ảnh", "Drag to compare");
    public static string PhotoSource => Pick("Trang gốc", "Original page");
    public static string PhotoLicense => Pick("Giấy phép", "License");
    public static string PhotosWereCropped => Pick("Ảnh đã được cắt để khớp nhau.", "The photos were cropped to match.");

    /// <summary>For a screen reader: which of the two photos the line leaves in sight.</summary>
    public static string PhotosShown(params string?[] credits) =>
        $"{Pick("Đang hiện ảnh", "Photos shown")}: {string.Join("; ", credits.OfType<string>())}";

    public static string PhotoYear(CatalogPhoto photo) => Pick(photo.YearVi, photo.YearEn);
    public static string PhotoText(CatalogEntry entry) => Pick(entry.TextVi, entry.TextEn);
}
