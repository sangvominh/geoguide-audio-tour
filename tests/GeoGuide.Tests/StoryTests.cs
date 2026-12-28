using GeoGuide.Shared;

namespace GeoGuide.Tests;

public class StoryTests
{
    private static readonly PoiDto Place = new()
    {
        Id = Guid.NewGuid(),
        Name = "Chợ",
        Contents = [new PoiContentDto { LanguageCode = "vi", Script = "Lời giới thiệu." }]
    };

    [Fact]
    public void A_place_without_stories_tells_its_introduction()
    {
        var story = Assert.Single(Story.Of(Place, "vi"));

        Assert.Equal(Place.Id, story.Id);
        Assert.Equal("Lời giới thiệu.", story.Script);
        Assert.Empty(story.Title);
    }

    [Fact]
    public void The_introduction_names_the_sources_of_its_text_but_not_those_of_the_position()
    {
        var text = new SourceDto { Name = "Wikipedia", Use = SourceUses.Content };
        var position = new SourceDto { Name = "OpenStreetMap", Use = SourceUses.Location };

        Assert.Equal([text], Assert.Single(Story.Of(Place with { Sources = [text, position] }, "vi")).Sources);
    }

    [Fact]
    public void Stories_keep_their_order_and_use_the_language_of_the_visitor_or_Vietnamese()
    {
        var both = new StoryDto { Id = Guid.NewGuid(), Texts = [Text("vi", "Một"), Text("en", "One")] };
        var onlyVietnamese = new StoryDto { Id = Guid.NewGuid(), Texts = [Text("vi", "Hai")] };
        var empty = new StoryDto { Id = Guid.NewGuid(), Texts = [Text("vi", "")] };

        var stories = Story.Of(Place with { Stories = [both, empty, onlyVietnamese] }, "en-US");

        Assert.Equal([both.Id, onlyVietnamese.Id], stories.Select(story => story.Id));
        Assert.Equal(["en", "vi"], stories.Select(story => story.LanguageCode));
        Assert.Equal(["One", "Hai"], stories.Select(story => story.Script));
    }

    [Theory]
    [InlineData("Một câu.", 1)]
    [InlineData("Câu một. Câu hai! Câu ba? Ông nói: “Đúng.” Hết.", 5)]
    [InlineData("Giá 10.000 đồng, xem tr. 5 và v.v. rồi đi.", 1)]
    [InlineData("Do J. Bourard thiết kế. Xong.", 2)]
    [InlineData("Dòng một\nDòng hai", 2)]
    [InlineData("", 1)]
    public void Splits_a_script_into_sentences_without_losing_a_letter(string text, int count)
    {
        var sentences = Sentences.Split(text);

        Assert.Equal(count, sentences.Count);
        Assert.Equal(text, string.Concat(sentences));
    }

    private static StoryTextDto Text(string language, string script) => new() { LanguageCode = language, Title = "T", Script = script };
}
