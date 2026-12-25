using Android.App;
using Android.Content.PM;
using Android.OS;
using AndroidX.Core.View;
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
        | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        UseWhiteStatusIcons(Window);
        SupportFragmentManager.RegisterFragmentLifecycleCallbacks(new ModalPageCallbacks(), false);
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
