using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using GeoGuide.Mobile.Features.Scan;
using GeoGuide.Shared;

namespace GeoGuide.Mobile;

[Activity(
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    LaunchMode = LaunchMode.SingleTask,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode
        | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
// The web page behind a QR code opens geoguide://p/{id}.
[IntentFilter(
    [Intent.ActionView],
    Categories = [Intent.CategoryDefault, Intent.CategoryBrowsable],
    DataScheme = PlaceLink.AppScheme,
    DataHost = PlaceLink.WebPath)]
public class MainActivity : MauiAppCompatActivity
{
    private static PlaceLinkInbox Links => IPlatformApplication.Current!.Services.GetRequiredService<PlaceLinkInbox>();

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        Links.StopListening();
        base.OnCreate(savedInstanceState);

        // Android repeats the old link when it restores the app or opens it from the recent apps.
        if (savedInstanceState is null && Intent?.Flags.HasFlag(ActivityFlags.LaunchedFromHistory) != true)
        {
            OpenLink(Intent);
        }
    }

    protected override void OnNewIntent(Intent? intent)
    {
        base.OnNewIntent(intent);
        OpenLink(intent);
    }

    private static void OpenLink(Intent? intent)
    {
        if (intent?.Action == Intent.ActionView && PlaceLink.Parse(intent.DataString) is { } poiId)
        {
            Links.Add(poiId);
        }
    }
}
