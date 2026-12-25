namespace MauiApp1.Services;

public class PoiApiOptions
{
    /// <summary>
    /// Address of the deployed server, for example "https://geoguide-cms.onrender.com/".
    /// While empty, the app connects to a server on the development machine.
    /// </summary>
    public const string ProductionBaseUrl = "";

    public string BaseUrl { get; set; } = "http://10.0.2.2:5005";
    public int TimeoutSeconds { get; set; } = 10;
    public bool EnablePlaybackLogs { get; set; } = true;
}
