namespace GeoGuide.Mobile.Controls;

/// <summary>Bars that move while a story is being read aloud, and rest when it stops.</summary>
public sealed class SoundWave : HorizontalStackLayout
{
    private const string AnimationName = "SoundWave";
    private const double RestingHeight = 0.3;

    /// <summary>Each bar reaches its full height at another moment.</summary>
    private static readonly double[] Peaks = [0.3, 0.7, 0.5, 0.2];

    public static readonly BindableProperty ColorProperty = BindableProperty.Create(
        nameof(Color), typeof(Color), typeof(SoundWave), Colors.White,
        propertyChanged: (view, _, value) => ((SoundWave)view).Paint((Color)value));

    public static readonly BindableProperty IsActiveProperty = BindableProperty.Create(
        nameof(IsActive), typeof(bool), typeof(SoundWave), false,
        propertyChanged: (view, _, _) => ((SoundWave)view).Refresh());

    public SoundWave()
    {
        Spacing = 3;
        HeightRequest = 24;
        VerticalOptions = LayoutOptions.Center;
        AutomationProperties.SetIsInAccessibleTree(this, false);
        foreach (var _ in Peaks)
        {
            Add(new BoxView { WidthRequest = 4, CornerRadius = 2, ScaleY = RestingHeight, Color = Color });
        }

        // An animation on a closed screen would keep that screen in memory.
        Loaded += (_, _) => Refresh();
        Unloaded += (_, _) => this.AbortAnimation(AnimationName);
    }

    public Color Color
    {
        get => (Color)GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    public bool IsActive
    {
        get => (bool)GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }

    private void Paint(Color color)
    {
        foreach (var bar in Children.Cast<BoxView>())
        {
            bar.Color = color;
        }
    }

    private void Refresh()
    {
        this.AbortAnimation(AnimationName);
        if (!IsActive || !IsLoaded || Motion.IsReduced)
        {
            // Without movement, bars of different heights still look like sound.
            for (var i = 0; i < Peaks.Length; i++)
            {
                ((BoxView)Children[i]).ScaleY = IsActive ? RestingHeight + Peaks[i] : RestingHeight;
            }

            return;
        }

        var wave = new Animation();
        for (var i = 0; i < Peaks.Length; i++)
        {
            var bar = (BoxView)Children[i];
            wave.Add(0, Peaks[i], new Animation(value => bar.ScaleY = value, RestingHeight, 1, Easing.SinInOut));
            wave.Add(Peaks[i], 1, new Animation(value => bar.ScaleY = value, 1, RestingHeight, Easing.SinInOut));
        }

        wave.Commit(this, AnimationName, rate: 33, length: 900, repeat: () => IsActive);
    }
}
