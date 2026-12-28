using System.Globalization;
using GeoGuide.Shared;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace GeoGuide.Cms.Web;

/// <summary>Lets the admin edit sources as text, one per line: name | title | address | use | day it was read.</summary>
public static class SourceLines
{
    public const string Field = "sourceLines";

    private const string Location = "vị trí";
    private const string Content = "nội dung";
    private const string DateFormat = "yyyy-MM-dd";

    public static string Format(IEnumerable<SourceDto> sources) => string.Join('\n', sources.Select(s => string.Join(" | ",
        s.Name, s.Title, s.Url, s.Use == SourceUses.Location ? Location : Content, s.AccessedOn.ToString(DateFormat, CultureInfo.InvariantCulture))));

    /// <summary>The use and the day can be left out: they become content and today.</summary>
    public static List<SourceDto> ParseSources(this ModelStateDictionary modelState, string? text)
    {
        var sources = new List<SourceDto>();
        foreach (var line in (text ?? "").Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = line.Split('|', StringSplitOptions.TrimEntries);
            var accessedOn = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7));
            if (parts.Length is < 3 or > 5
                || parts[0].Length == 0
                || !Uri.TryCreate(parts[2], UriKind.Absolute, out var url) || url.Scheme is not ("https" or "http")
                || (parts.Length == 5 && !DateOnly.TryParseExact(parts[4], DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out accessedOn)))
            {
                modelState.AddModelError(Field, $"Dòng nguồn chưa đúng mẫu: {line}");
                continue;
            }

            sources.Add(new SourceDto
            {
                Name = parts[0],
                Title = parts[1],
                Url = parts[2],
                Use = parts.Length > 3 && parts[3].Equals(Location, StringComparison.OrdinalIgnoreCase) ? SourceUses.Location : SourceUses.Content,
                AccessedOn = accessedOn
            });
        }

        return sources;
    }
}
