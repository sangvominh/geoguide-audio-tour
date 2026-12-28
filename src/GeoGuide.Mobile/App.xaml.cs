using GeoGuide.Mobile.Features.Map;
using GeoGuide.Mobile.Features.Startup;

namespace GeoGuide.Mobile;

public partial class App : Application
{
    private readonly IServiceProvider _services;

    public App(IServiceProvider services)
    {
        InitializeComponent();
        _services = services;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        // Android also comes here when it builds the screen again, for example after the text size was changed.
        return new Window(AppSettings.Language is null || AppSettings.IsStartingUp
            ? _services.GetRequiredService<StartupPage>()
            : _services.GetRequiredService<MapPage>());
    }

    public void ShowMap()
    {
        AppSettings.IsStartingUp = false;
        Windows[0].Page = _services.GetRequiredService<MapPage>();
    }
}
