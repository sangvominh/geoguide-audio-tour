using GeoGuide.Cms.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace GeoGuide.Cms.Web;

/// <summary>Rules shared by the admin's and the seller's form for a place.</summary>
public static class PlaceForm
{
    /// <summary>Suggestions only: any other category can be typed.</summary>
    public static readonly string[] Categories =
        ["Ẩm thực", "Ăn vặt", "Món nước", "Đồ nướng", "Đặc sản", "Tráng miệng", "Tham quan", "Bảo tàng", "Công viên"];

    /// <summary>Refuses 0, 0: it is in the sea off Africa and means that no position was chosen.</summary>
    public static void RequirePosition(this ModelStateDictionary modelState, double latitude, double longitude)
    {
        if (latitude == 0 && longitude == 0)
        {
            modelState.AddModelError(nameof(Poi.Latitude), "Hãy chọn vị trí trên bản đồ.");
        }
    }

    public static void SetCategory(this Poi poi, string label)
    {
        if (poi.CategoryLabel != label)
        {
            poi.CategoryLabel = label;
            poi.CategoryKey = Slug.From(label);
        }
    }
}
