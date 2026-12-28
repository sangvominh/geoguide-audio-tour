namespace GeoGuide.Mobile.Controls;

/// <summary>
/// All movement in the app, so that every screen moves the same way.
/// Movement shows what changed; nothing has to be waited for. Phones set to reduce motion only get the end state.
/// </summary>
public static class Motion
{
    /// <summary>A button, a mark or a line of text that changes in place.</summary>
    public const uint Quick = 160;

    /// <summary>A panel or a photo that appears.</summary>
    public const uint Appear = 320;

    private const double RiseDistance = 24;

    public static bool IsReduced =>
#if IOS
        UIKit.UIAccessibility.IsReduceMotionEnabled;
#else
        Android.Provider.Settings.Global.GetFloat(
            Android.App.Application.Context.ContentResolver, Android.Provider.Settings.Global.AnimatorDurationScale, 1) == 0;
#endif

    /// <summary>Shows a panel that slides up a little while it fades in.</summary>
    public static async Task RiseAsync(VisualElement view, uint delay = 0)
    {
        if (IsReduced)
        {
            view.Opacity = 1;
            view.TranslationY = 0;
            return;
        }

        view.Opacity = 0;
        view.TranslationY = RiseDistance;
        await Task.Delay((int)delay);
        await Task.WhenAll(
            view.FadeToAsync(1, Appear, Easing.CubicOut),
            view.TranslateToAsync(0, 0, Appear, Easing.CubicOut));
    }

    /// <summary>Replaces what a view shows: it fades out, changes, and fades in.</summary>
    public static async Task SwapAsync(VisualElement view, Action change)
    {
        if (IsReduced)
        {
            change();
            return;
        }

        await view.FadeToAsync(0, Quick, Easing.CubicIn);
        change();
        await view.FadeToAsync(1, Quick, Easing.CubicOut);
    }
}
