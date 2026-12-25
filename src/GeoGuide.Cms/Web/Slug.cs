using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace GeoGuide.Cms.Web;

public static class Slug
{
    /// <summary>Turns "Quán Ốc Đêm" into "quan-oc-dem".</summary>
    public static string From(string text)
    {
        var letters = text.ToLowerInvariant().Replace('đ', 'd').Normalize(NormalizationForm.FormD)
            .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark);
        var slug = Regex.Replace(string.Concat(letters), "[^a-z0-9]+", "-");
        return slug[..Math.Min(slug.Length, 80)].Trim('-');
    }
}
