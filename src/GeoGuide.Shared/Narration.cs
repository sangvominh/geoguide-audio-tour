namespace GeoGuide.Shared;

/// <summary>What to play for a place. LanguageCode is the language of Text, so the right voice reads it.</summary>
public sealed record Narration(string LanguageCode, string Text, string? AudioUrl)
{
    /// <summary>
    /// Picks the visitor's language, then Vietnamese, then any other content.
    /// A place without content is introduced by its name and description, which are written in Vietnamese.
    /// </summary>
    public static Narration For(PoiDto poi, string preferredLanguage)
    {
        var preferred = Languages.Normalize(preferredLanguage);
        var introduction = $"{poi.Name}. {poi.Description}";

        var content = poi.Contents
            .Where(c => !string.IsNullOrWhiteSpace(c.Script) || !string.IsNullOrWhiteSpace(c.AudioUrl))
            .OrderBy(c => Languages.Normalize(c.LanguageCode) switch
            {
                var language when language == preferred => 0,
                Languages.Vietnamese => 1,
                _ => 2
            })
            .ThenBy(c => string.IsNullOrWhiteSpace(c.AudioUrl))
            .FirstOrDefault();

        if (content is null)
        {
            return new Narration(Languages.Vietnamese, introduction, null);
        }

        if (!string.IsNullOrWhiteSpace(content.Script))
        {
            return new Narration(Languages.Normalize(content.LanguageCode), content.Script, content.AudioUrl);
        }

        // Only a recording: if it cannot be played, read a script in the same language, else the introduction.
        var script = poi.Contents.FirstOrDefault(c =>
            Languages.Normalize(c.LanguageCode) == Languages.Normalize(content.LanguageCode)
            && !string.IsNullOrWhiteSpace(c.Script))?.Script;

        return script is null
            ? new Narration(Languages.Vietnamese, introduction, content.AudioUrl)
            : new Narration(Languages.Normalize(content.LanguageCode), script, content.AudioUrl);
    }
}
