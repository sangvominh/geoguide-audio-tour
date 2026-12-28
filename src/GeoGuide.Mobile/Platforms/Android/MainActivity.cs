using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using AndroidX.Core.View;
using GeoGuide.Mobile.Features.Scan;
using GeoGuide.Shared;
using DialogFragment = AndroidX.Fragment.App.DialogFragment;
using Fragment = AndroidX.Fragment.App.Fragment;
using FragmentManager = AndroidX.Fragment.App.FragmentManager;
using Window = Android.Views.Window;

namespace GeoGuide.Mobile;

[Activity(
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    LaunchMode = LaunchMode.SingleTask,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode
        | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density
        | ConfigChanges.Mcc | ConfigChanges.Mnc | ConfigChanges.Keyboard | ConfigChanges.KeyboardHidden | ConfigChanges.Navigation)]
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
        UseWhiteStatusIcons(Window);
        SupportFragmentManager.RegisterFragmentLifecycleCallbacks(new ModalPageCallbacks(), false);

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

    /// <summary>Every screen has the dark Brand color behind the clock and battery, so those must be white.</summary>
    private static void UseWhiteStatusIcons(Window? window)
    {
        if (window is not null && WindowCompat.GetInsetsController(window, window.DecorView) is { } controller)
        {
            controller.AppearanceLightStatusBars = false;
        }
    }

    /// <summary>MAUI shows a modal page in a window of its own.</summary>
    private sealed class ModalPageCallbacks : FragmentManager.FragmentLifecycleCallbacks
    {
        public override void OnFragmentStarted(FragmentManager manager, Fragment fragment)
        {
            if (fragment is DialogFragment modal)
            {
                UseWhiteStatusIcons(modal.Dialog?.Window);
            }
        }
    }
}
