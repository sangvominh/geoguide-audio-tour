namespace GeoGuide.Shared;

/// <summary>One story about a place, in the language in which it is told.</summary>
/// <param name="Title">Empty for the introduction of a place that has no stories of its own yet.</param>
public sealed record Story(Guid Id, string LanguageCode, string Title, string Script, string? AudioUrl, IReadOnlyList<SourceDto> Sources)
{
    /// <summary>The stories of a place in the order to tell them; always at least one.</summary>
    public static IReadOnlyList<Story> Of(PoiDto poi, string preferredLanguage)
    {
        var preferred = Languages.Normalize(preferredLanguage);
        var stories = poi.Stories
            .Select(story => (story, text: TextFor(story, preferred)))
            .Where(item => item.text is not null)
            .Select(item => new Story(
                item.story.Id, Languages.Normalize(item.text!.LanguageCode), item.text.Title, item.text.Script, null, item.story.Sources))
            .ToList();

        if (stories.Count > 0)
        {
            return stories;
        }

        var introduction = Narration.For(poi, preferredLanguage);
        return [new Story(poi.Id, introduction.LanguageCode, string.Empty, introduction.Text, introduction.AudioUrl,
            [.. poi.Sources.Where(source => source.Use == SourceUses.Content)])];
    }

    /// <summary>At the pace of the phone's voice, about 150 words a minute.</summary>
    public int Minutes => Math.Max(1, (int)Math.Round(Script.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length / 150.0));

    /// <summary>The visitor's language, then Vietnamese, then any other.</summary>
    private static StoryTextDto? TextFor(StoryDto story, string preferred) => story.Texts
        .Where(text => !string.IsNullOrWhiteSpace(text.Script))
        .OrderBy(text => Languages.Normalize(text.LanguageCode) switch
        {
            var language when language == preferred => 0,
            Languages.Vietnamese => 1,
            _ => 2
        })
        .FirstOrDefault();
}
