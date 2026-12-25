using Foundation;
using GeoGuide.Mobile.Features.Narration;
using UIKit;

namespace GeoGuide.Mobile;

[Register("AppDelegate")]
public class AppDelegate : MauiUIApplicationDelegate
{
    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

    public override bool FinishedLaunching(UIApplication application, NSDictionary? launchOptions)
    {
        var launched = base.FinishedLaunching(application, launchOptions!);
        NarrationSound.Attach(IPlatformApplication.Current!.Services.GetRequiredService<NarrationPlayer>());
        return launched;
    }
}
