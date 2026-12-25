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

    public static bool AutoPlay
    {
        get => Preferences.Default.Get("auto_play", true);
        set => Preferences.Default.Set("auto_play", value);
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
