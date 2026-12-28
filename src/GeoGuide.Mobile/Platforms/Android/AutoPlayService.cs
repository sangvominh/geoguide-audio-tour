using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using AndroidX.Core.App;

// Older Android versions ignore the service type and PendingIntentFlags.Immutable.
#pragma warning disable CA1416

namespace GeoGuide.Mobile.Features.Location;

/// <summary>
/// Keeps the app working while the screen is off or another app is in front. Android demands a notification for that;
/// it has a button to stop. Runs from <see cref="LocationTracker.StartAsync"/> until the visitor stops or closes the app.
/// </summary>
[Service(Exported = false, ForegroundServiceType = ForegroundService.TypeLocation)]
public sealed class AutoPlayService : Service
{
    private const string StopAction = "stop";
    private const string ChannelId = "auto_play";
    private const int NotificationId = 1;

    private PowerManager.WakeLock? _wakeLock;

    /// <summary>Call while the app is on screen: Android refuses it to a hidden app.</summary>
    public static void Start(Context context)
    {
        try
        {
            context.StartService(new Intent(context, typeof(AutoPlayService)));
        }
        catch (Java.Lang.IllegalStateException ex)
        {
            Console.WriteLine($"GeoGuide cannot read with the screen off: {ex.Message}");
        }
    }

    public static void Stop(Context context) => context.StopService(new Intent(context, typeof(AutoPlayService)));

    public override IBinder? OnBind(Intent? intent) => null;

    public override StartCommandResult OnStartCommand(Intent? intent, StartCommandFlags flags, int startId)
    {
        if (intent?.Action == StopAction)
        {
            IPlatformApplication.Current!.Services.GetRequiredService<LocationTracker>().StopAutoPlay();
            return StartCommandResult.NotSticky;
        }

        try
        {
            ServiceCompat.StartForeground(this, NotificationId, BuildNotification(), (int)ForegroundService.TypeLocation);
        }
        catch (Exception ex) when (ex is Java.Lang.IllegalStateException or Java.Lang.SecurityException)
        {
            Console.WriteLine($"GeoGuide cannot read with the screen off: {ex.Message}");
            StopSelf();
            return StartCommandResult.NotSticky;
        }

        // Without this the processor sleeps between two positions, also in the middle of a narration.
        if (_wakeLock is null)
        {
            _wakeLock = ((PowerManager)GetSystemService(PowerService)!).NewWakeLock(WakeLockFlags.Partial, "GeoGuide:AutoPlay")!;
            _wakeLock.Acquire();
        }

        return StartCommandResult.NotSticky;
    }

    /// <summary>The visitor swiped the app away, which means: stop everything.</summary>
    public override void OnTaskRemoved(Intent? rootIntent)
    {
        StopSelf();
        Process.KillProcess(Process.MyPid());
    }

    public override void OnDestroy()
    {
        _wakeLock?.Release();
        _wakeLock = null;
        base.OnDestroy();
    }

    private Notification BuildNotification()
    {
        // Creating the channel again only updates its name.
        NotificationManagerCompat.From(this)!.CreateNotificationChannel(
            new NotificationChannelCompat.Builder(ChannelId, NotificationManagerCompat.ImportanceLow)
                .SetName(AppText.AutoPlay)!
                .Build()!);

        var open = PackageManager!.GetLaunchIntentForPackage(PackageName!);
        var stop = new Intent(this, typeof(AutoPlayService)).SetAction(StopAction);

        return new NotificationCompat.Builder(this, ChannelId)
            .SetSmallIcon(Resource.Drawable.ic_notification)!
            .SetContentTitle(AppText.AutoPlay)!
            .SetContentText(AppText.ScreenCanBeOff)!
            .SetContentIntent(PendingIntent.GetActivity(this, 0, open, PendingIntentFlags.Immutable))!
            .AddAction(0, AppText.Stop, PendingIntent.GetService(this, 0, stop, PendingIntentFlags.Immutable))!
            .SetOngoing(true)!
            .SetForegroundServiceBehavior(NotificationCompat.ForegroundServiceImmediate)!
            .Build()!;
    }
}
