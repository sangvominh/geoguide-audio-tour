namespace GeoGuide.Mobile.Controls;

/// <summary>One bar for each story of a place, on a Brand background: heard, being read, and still to come.</summary>
public sealed class StorySteps : Grid
{
    public static readonly BindableProperty HeardProperty = BindableProperty.Create(
        nameof(Heard), typeof(IReadOnlyList<bool>), typeof(StorySteps),
        propertyChanged: (view, _, value) => ((StorySteps)view).Show((IReadOnlyList<bool>?)value ?? []));

    public StorySteps()
    {
        ColumnSpacing = 4;
        HeightRequest = 4;
        // The screen says "story 2 of 4" in words; the bars add nothing for a screen reader.
        AutomationProperties.SetIsInAccessibleTree(this, false);
    }

    /// <summary>For a list of places, where no story is open. A page with an open story calls Show.</summary>
    public IReadOnlyList<bool>? Heard
    {
        get => (IReadOnlyList<bool>?)GetValue(HeardProperty);
        set => SetValue(HeardProperty, value);
    }

    /// <param name="heard">One entry for each story, in the order they are told.</param>
    /// <param name="current">The story on screen, or null when none is.</param>
    public void Show(IReadOnlyList<bool> heard, int? current = null)
    {
        if (ColumnDefinitions.Count != heard.Count)
        {
            Clear();
            ColumnDefinitions.Clear();
            for (var i = 0; i < heard.Count; i++)
            {
                ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
                this.Add(new BoxView { CornerRadius = 2 }, i);
            }
        }

        for (var i = 0; i < heard.Count; i++)
        {
            var key = i == current ? "AccentOnBrand" : heard[i] ? "Heard" : "OnBrandMuted";
            var bar = (BoxView)Children[i];
            bar.Color = (Color)Application.Current!.Resources[key];
            bar.Opacity = i == current || heard[i] ? 1 : 0.4;
        }
    }
}
