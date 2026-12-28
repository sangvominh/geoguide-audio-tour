using GeoGuide.Mobile.Controls;
using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.Places;

/// <summary>One story: its title, and when it is open also the text, with the sentence being read marked.</summary>
public partial class StoryCard : ContentView
{
    private readonly List<Span> _sentences;
    private readonly string _details;
    private int? _marked;

    /// <param name="number">1 for the first story.</param>
    public StoryCard(Story story, int number, int count)
    {
        InitializeComponent();
        TitleLabel.Text = story.Title.Length > 0 ? story.Title : AppText.Introduction;
        _details = count > 1
            ? $"{AppText.StoryNumber(number, count)} • {AppText.StoryLength(story.Minutes)}"
            : AppText.StoryLength(story.Minutes);

        _sentences = Sentences.Split(story.Script).Select(sentence => new Span { Text = sentence }).ToList();
        var text = new FormattedString();
        foreach (var sentence in _sentences)
        {
            text.Spans.Add(sentence);
        }

        ScriptLabel.FormattedText = text;
    }

    /// <summary>The visitor chose this story.</summary>
    public event EventHandler? Tapped;

    public void Show(bool isOpen, bool isPlaying, bool isHeard)
    {
        ScriptLabel.IsVisible = isOpen;
        DetailsLabel.Text = isHeard ? $"{_details} • {AppText.Heard}" : _details;
        StateIcon.Text = isPlaying ? Icons.Speaking : isHeard ? Icons.Done : null;
        Frame.Stroke = (Color)Application.Current!.Resources[isPlaying ? "Accent" : "Line"];
    }

    /// <param name="sentence">Counted from 0; null to mark none.</param>
    public void Mark(int? sentence)
    {
        if (sentence == _marked)
        {
            return;
        }

        if (_marked is { } old)
        {
            _sentences[old].BackgroundColor = Colors.Transparent;
        }

        _marked = sentence < _sentences.Count ? sentence : null;
        if (_marked is { } current)
        {
            _sentences[current].BackgroundColor = (Color)Application.Current!.Resources["AccentTrack"];
        }
    }

    private void OnHeaderTapped(object? sender, TappedEventArgs e) => Tapped?.Invoke(this, EventArgs.Empty);
}
