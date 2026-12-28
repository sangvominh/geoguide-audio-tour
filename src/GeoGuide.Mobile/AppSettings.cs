using System.Text.Json;
using GeoGuide.Shared;

namespace GeoGuide.Mobile;

/// <summary>The few choices the app remembers on the phone.</summary>
public static class AppSettings
{
    /// <summary>Language of the narration and the interface; null until the visitor has chosen one.</summary>
    public static string? Language
    {
        get => Preferences.Default.Get<string?>("language", null);
        set => Preferences.Default.Set("language", value);
    }

    /// <summary>True from choosing the language for the first time until the map opens.</summary>
    public static bool IsStartingUp
    {
        get => Preferences.Default.Get("is_starting_up", false);
        set => Preferences.Default.Set("is_starting_up", value);
    }

    public static bool AutoPlay
    {
        get => Preferences.Default.Get("auto_play", true);
        set => Preferences.Default.Set("auto_play", value);
    }

    /// <summary>The tour the visitor is on; null when there is none.</summary>
    public static Guid? TourId
    {
        get => Guid.TryParse(Preferences.Default.Get<string?>("tour_id", null), out var id) ? id : null;
        set => Preferences.Default.Set("tour_id", value?.ToString());
    }

    /// <summary>The tour made from the time the visitor had; the server does not know it.</summary>
    public static TourDto? BuiltTour
    {
        get => Preferences.Default.Get<string?>("built_tour", null) is { } json
            ? JsonSerializer.Deserialize<TourDto>(json, JsonSerializerOptions.Web)
            : null;
        set => Preferences.Default.Set("built_tour", value is null ? null : JsonSerializer.Serialize(value, JsonSerializerOptions.Web));
    }

    /// <summary>Stops of that tour which the visitor has heard or skipped.</summary>
    public static IReadOnlyCollection<Guid> TourDone
    {
        get => Preferences.Default.Get("tour_done", string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(Guid.Parse)
            .ToList();
        set => Preferences.Default.Set("tour_done", string.Join(',', value));
    }

    /// <summary>A random id, only used to count how many phones have listened.</summary>
    public static string DeviceId
    {
        get
        {
            var id = Preferences.Default.Get("device_id", string.Empty);
            if (id.Length == 0)
            {
                id = Guid.NewGuid().ToString("N");
                Preferences.Default.Set("device_id", id);
            }

            return id;
        }
    }
}
