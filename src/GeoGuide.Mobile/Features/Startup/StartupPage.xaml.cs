using GeoGuide.Mobile.Features.Location;

namespace GeoGuide.Mobile.Features.Startup;

/// <summary>Shown once: the visitor chooses a language and allows location access.</summary>
public partial class StartupPage : ContentPage
{
    public StartupPage()
    {
        InitializeComponent();
    }

    private async void OnLanguageClicked(object? sender, EventArgs e)
    {
        IsEnabled = false;
        AppSettings.Language = (string)((Button)sender!).CommandParameter;

        // The map also works without permission, and asks again there.
        await LocationTracker.RequestPermissionAsync();
        ((App)Application.Current!).ShowMap();
    }
}
