using GeoGuide.Shared;

namespace GeoGuide.Mobile;

/// <summary>Interface text about old and recent photos.</summary>
public static partial class AppText
{
    public static string ThenNow => Pick("Sài Gòn xưa và nay", "Saigon then and now");
    public static string ThenNowHint => Pick("Kéo để so ảnh", "Drag to compare photos");
    public static string Previous => Pick("Trước", "Previous");
    public static string Next => Pick("Tiếp", "Next");
    public static string OpenSource => Pick("Mở trang nguồn", "Open the source page");
    public static string Cropped => Pick("Ảnh đã được cắt và thu nhỏ cho khớp nhau.", "Photos were cropped and resized to match.");

    public static string Then(string year) => Pick($"Xưa • {year}", $"Then • {year}");
    public static string Now(string year) => Pick($"Nay • {year}", $"Now • {year}");
    public static string Name(ThenNowPair pair) => Pick(pair.NameVi, pair.NameEn);
    public static string Text(ThenNowPair pair) => Pick(pair.TextVi, pair.TextEn);

    public static string Credit(ThenNowPhoto photo) =>
        Pick($"Ảnh {photo.Year}: {photo.Author}, {photo.License}", $"Photo {photo.Year}: {photo.Author}, {photo.License}");
}
