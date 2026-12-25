using GeoGuide.Shared;

namespace GeoGuide.Tests;

public class NarrationTests
{
    [Theory]
    [InlineData("en", "en", "Hello")]
    [InlineData("en-US", "en", "Hello")]
    [InlineData("vi", "vi", "Xin chào")]
    [InlineData("fr", "vi", "Xin chào")]
    public void Uses_the_visitors_language_or_Vietnamese(string preferred, string language, string text)
    {
        var narration = Narration.For(Poi(Script("en", "Hello"), Script("vi-VN", "Xin chào")), preferred);

        Assert.Equal((language, text), (narration.LanguageCode, narration.Text));
    }

    [Fact]
    public void A_place_without_content_is_introduced_by_its_description()
    {
        var narration = Narration.For(Poi(), "en");

        Assert.Equal(("vi", "Chợ. Mô tả"), (narration.LanguageCode, narration.Text));
    }

    [Fact]
    public void A_recording_keeps_the_script_to_read_when_offline()
    {
        var recording = new PoiContentDto { LanguageCode = "vi", AudioUrl = "https://example.com/a.mp3" };

        var narration = Narration.For(Poi(Script("vi", "Xin chào"), recording), "vi");

        Assert.Equal(("Xin chào", "https://example.com/a.mp3"), (narration.Text, narration.AudioUrl));
    }

    private static PoiContentDto Script(string language, string text) => new() { LanguageCode = language, Script = text };

    private static PoiDto Poi(params PoiContentDto[] contents) =>
        new() { Id = Guid.NewGuid(), Name = "Chợ", Description = "Mô tả", Contents = contents };
}
