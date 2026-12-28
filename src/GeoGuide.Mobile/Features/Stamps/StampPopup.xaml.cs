namespace GeoGuide.Mobile.Features.Stamps;

/// <summary>Presses a new stamp onto the map for a few seconds. Taps go through it, so it is never in the way.</summary>
public partial class StampPopup : ContentView
{
    private static readonly TimeSpan Duration = TimeSpan.FromSeconds(6);

    private int _shown;

    public StampPopup()
    {
        InitializeComponent();
    }

    public async Task ShowAsync(StampArt art, DateTimeOffset earnedAt)
    {
        var turn = ++_shown;
        Stamp.Art = art;
        Stamp.Date = AppText.StampDate(earnedAt);
        TitleLabel.Text = AppText.NewStamp;
        NameLabel.Text = art.Name;
        IsVisible = true;

        // The stamp comes down on the paper.
        Stamp.Scale = 2.2;
        Stamp.Opacity = 0;
        await Task.WhenAll(Stamp.ScaleToAsync(1, 350, Easing.CubicIn), Stamp.FadeToAsync(1, 250));
        Tap();

        await Task.Delay(Duration);
        if (turn == _shown)
        {
            IsVisible = false;
        }
    }

    /// <summary>A short tap in the hand. A phone that refuses it must not keep the stamp on the map.</summary>
    private static void Tap()
    {
        try
        {
            HapticFeedback.Default.Perform(HapticFeedbackType.LongPress);
        }
        catch (Exception exception) when (exception is FeatureNotSupportedException or PermissionException)
        {
            Console.WriteLine($"GeoGuide could not tap: {exception.Message}");
        }
    }
}
