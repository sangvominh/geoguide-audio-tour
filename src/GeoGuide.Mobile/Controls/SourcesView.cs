using GeoGuide.Shared;

namespace GeoGuide.Mobile.Controls;

/// <summary>Lists where a text comes from. A tap opens the page, so the visitor can check it.</summary>
public sealed class SourcesView : VerticalStackLayout
{
    /// <summary>Hides the list when there is no source.</summary>
    public void Show(IReadOnlyList<SourceDto> sources)
    {
        Children.Clear();
        IsVisible = sources.Count > 0;
        Children.Add(new Label { Text = AppText.Sources, Style = StyleOf("HeadingText") });
        foreach (var source in sources)
        {
            Children.Add(source.Url.Length == 0 ? new Label { Text = source.Title, Style = StyleOf("CaptionText") } : Link(source));
        }
    }

    private static Label Link(SourceDto source)
    {
        var label = new Label
        {
            Text = $"{source.Name}: {source.Title}\n{AppText.SourceDetails(source)}",
            Style = StyleOf("CaptionText"),
            TextColor = (Color)Application.Current!.Resources["Primary"],
            Padding = new Thickness(0, 6),
            MinimumHeightRequest = 48,
            VerticalTextAlignment = TextAlignment.Center
        };
        SemanticProperties.SetHint(label, AppText.OpensInBrowser);

        var tap = new TapGestureRecognizer();
        tap.Tapped += async (_, _) => await OpenAsync(source.Url);
        label.GestureRecognizers.Add(tap);
        return label;
    }

    private static async Task OpenAsync(string url)
    {
        try
        {
            await Browser.Default.OpenAsync(url, BrowserLaunchMode.SystemPreferred);
        }
        catch (Exception)
        {
            // A phone without a browser: the name and title are still readable.
        }
    }

    private static Style StyleOf(string key) => (Style)Application.Current!.Resources[key];
}
