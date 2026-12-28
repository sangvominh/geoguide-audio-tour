using GeoGuide.Shared;

namespace GeoGuide.Mobile.Controls;

/// <summary>The words of a story on a Brand background. The sentence being read stands out, so the visitor can follow.</summary>
public sealed class SpokenText : Label
{
    private readonly double _lineHeight;
    private IReadOnlyList<Span> _sentences = [];

    public SpokenText()
    {
        Style = (Style)Application.Current!.Resources["StoryText"];

        // Only the sentences carry it: Android applies both when the label is on screen before its text.
        _lineHeight = LineHeight;
        LineHeight = -1;
    }

    public void Show(string script)
    {
        _sentences = Sentences.Split(script).Select(NewSpan).ToList();
        var text = new FormattedString();
        foreach (var sentence in _sentences)
        {
            text.Spans.Add(sentence);
        }

        FormattedText = text;
        Highlight(null);
    }

    /// <summary>A span does not take over the font of its label.</summary>
    private Span NewSpan(string sentence) => new() { Text = sentence, FontFamily = FontFamily, FontSize = FontSize, LineHeight = _lineHeight };

    /// <param name="current">The sentence being read, counted from 0; null while nothing is read, which leaves the whole text bright.</param>
    public void Highlight(int? current)
    {
        for (var i = 0; i < _sentences.Count; i++)
        {
            _sentences[i].TextColor = (Color)Application.Current!.Resources[current is null || current == i ? "OnBrand" : "OnBrandMuted"];
        }
    }
}
