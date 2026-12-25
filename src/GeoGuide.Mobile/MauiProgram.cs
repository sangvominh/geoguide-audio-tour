using System.Reflection;
using GeoGuide.Mobile.Features.Location;
using GeoGuide.Mobile.Features.Map;
using GeoGuide.Mobile.Features.Narration;
using GeoGuide.Mobile.Features.Scan;
using GeoGuide.Mobile.Features.Startup;
using GeoGuide.Mobile.Features.Sync;
using GeoGuide.Shared;
using SkiaSharp.Views.Maui.Controls.Hosting;
using ZXing.Net.Maui.Controls;

namespace GeoGuide.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseSkiaSharp()
            .UseBarcodeReader()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                fonts.AddFont("MaterialIcons-Regular.ttf", "MaterialIcons");
            });

        builder.Services.AddSingleton(new HttpClient
        {
            BaseAddress = new Uri(ServerUrl),
            // Free hosting can need about a minute to wake up. The app shows saved places meanwhile.
            Timeout = TimeSpan.FromSeconds(90)
        });
        builder.Services.AddSingleton<LocalDatabase>();
        builder.Services.AddSingleton<PoiStore>();
        builder.Services.AddSingleton<PlaybackLogQueue>();
        builder.Services.AddSingleton<LocationTracker>();
        builder.Services.AddSingleton<AutoPlayRule>();
        builder.Services.AddSingleton<PhoneVoice>();
        builder.Services.AddSingleton<NarrationPlayer>();
        builder.Services.AddSingleton<PlaceLinkInbox>();
        builder.Services.AddTransient<StartupPage>();
        builder.Services.AddTransient<MapPage>();

        return builder.Build();
    }

    private static string ServerUrl => typeof(MauiProgram).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>()
        .First(attribute => attribute.Key == "ServerUrl")
        .Value!.TrimEnd('/') + "/";
}
