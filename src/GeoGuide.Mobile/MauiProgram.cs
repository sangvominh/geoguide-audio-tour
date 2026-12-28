using System.Reflection;
using GeoGuide.Mobile.Features.Location;
using GeoGuide.Mobile.Features.Map;
using GeoGuide.Mobile.Features.Narration;
using GeoGuide.Mobile.Features.Scan;
using GeoGuide.Mobile.Features.Startup;
using GeoGuide.Mobile.Features.Stamps;
using GeoGuide.Mobile.Features.Sync;
using GeoGuide.Mobile.Features.Tours;
using GeoGuide.Shared;
using Microsoft.Maui.Handlers;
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
                fonts.AddFont("BeVietnamPro-Regular.ttf", "Body");
                fonts.AddFont("BeVietnamPro-SemiBold.ttf", "BodyStrong");
                fonts.AddFont("BarlowCondensed-Bold.ttf", "Display");
                fonts.AddFont("MaterialIcons-Regular.ttf", "MaterialIcons");
            });

        // Entries sit in a rounded InputBox, so the phone's own underline or border would be a second frame.
        EntryHandler.Mapper.AppendToMapping("NoFrame", (handler, _) =>
#if IOS
            handler.PlatformView.BorderStyle = UIKit.UITextBorderStyle.None);
#else
            handler.PlatformView.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent));
#endif

        builder.Services.AddSingleton(new HttpClient
        {
            BaseAddress = new Uri(ServerUrl),
            // Free hosting can need about a minute to wake up. The app shows saved places meanwhile.
            Timeout = TimeSpan.FromSeconds(90)
        });
        builder.Services.AddSingleton<LocalDatabase>();
        builder.Services.AddSingleton<PoiStore>();
        builder.Services.AddSingleton<TourStore>();
        builder.Services.AddSingleton<PlaybackLogQueue>();
        builder.Services.AddSingleton<LocationTracker>();
        builder.Services.AddSingleton<AutoPlayRule>();
        builder.Services.AddSingleton<PhoneVoice>();
        builder.Services.AddSingleton<TourGuide>();
        builder.Services.AddSingleton<StampBook>();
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
