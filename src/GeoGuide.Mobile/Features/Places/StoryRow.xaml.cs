using GeoGuide.Mobile.Controls;

namespace GeoGuide.Mobile.Features.Places;

/// <summary>One story in the list of a place.</summary>
public partial class StoryRow : ContentView
{
    private readonly string _length;

    /// <param name="number">1 for the first story.</param>
    public StoryRow(int number, string title, int minutes)
    {
        InitializeComponent();
        TitleLabel.Text = $"{number}. {title}";
        _length = AppText.StoryLength(minutes);
    }

    public event EventHandler? Clicked;

    public void Show(bool isOpen, bool isHeard)
    {
        LengthLabel.Text = isHeard ? $"{_length} • {AppText.Heard}" : _length;
        HeardIcon.Text = isHeard ? Icons.Done : null;
        Frame.Stroke = (Color)Application.Current!.Resources[isOpen ? "AccentOnBrand" : "BrandSoft"];
    }

    private void OnTapped(object? sender, TappedEventArgs e) => Clicked?.Invoke(this, EventArgs.Empty);
}
