using System.Globalization;
using System.Text;

namespace GeoGuide.Shared;

/// <summary>Finds places the way people type on a phone: without accents, in any case, in Vietnamese or English.</summary>
public static class PlaceSearch
{
    /// <param name="texts">What is known about the place, such as its names and the titles of its stories.</param>
    /// <returns>True when every word that was typed is in one of the texts.</returns>
    public static bool Matches(string? typed, params IEnumerable<string?> texts)
    {
        var words = Plain(typed).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var known = texts.Select(Plain).ToList();
        return words.All(word => known.Any(text => text.Contains(word, StringComparison.Ordinal)));
    }

    /// <summary>"Nhà thờ Đức Bà" becomes "nha tho duc ba".</summary>
    private static string Plain(string? text)
    {
        var plain = new StringBuilder();
        foreach (var letter in (text ?? string.Empty).ToLowerInvariant().Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(letter) != UnicodeCategory.NonSpacingMark)
            {
                plain.Append(letter == 'đ' ? 'd' : letter);
            }
        }

        return plain.ToString();
    }
}
