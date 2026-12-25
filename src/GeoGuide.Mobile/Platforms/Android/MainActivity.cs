using Android.App;
using Android.Content.PM;
using Android.OS;
using AndroidX.Core.View;

namespace GeoGuide.Mobile;

[Activity(
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    LaunchMode = LaunchMode.SingleTask,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode
        | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        // Every screen has the dark Brand color behind the clock and battery, so those must be white.
        WindowCompat.GetInsetsController(Window!, Window!.DecorView)!.AppearanceLightStatusBars = false;
    }
}
