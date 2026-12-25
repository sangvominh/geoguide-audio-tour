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
        return new Window(AppSettings.Language is null
            ? _services.GetRequiredService<StartupPage>()
            : _services.GetRequiredService<MapPage>());
    }

    public void ShowMap() => Windows[0].Page = _services.GetRequiredService<MapPage>();
}
