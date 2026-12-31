using System.Net.Http.Json;
using System.Text.Json;
using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.Sync;

/// <summary>Provides the places: at once from the phone, then from the server when it answers.</summary>
public sealed class PoiStore(HttpClient http, LocalDatabase database)
{
    /// <summary>The places saved last time, or the ones shipped with the app on the first run.</summary>
    public async Task<IReadOnlyList<PoiDto>> LoadSavedAsync()
    {
        var json = await database.GetPoisJsonAsync();
        if (json is null)
        {
            await using var stream = await FileSystem.OpenAppPackageFileAsync("poi-fallback.json");
            using var reader = new StreamReader(stream);
            json = await reader.ReadToEndAsync();
        }

        return InChosenLanguage(JsonSerializer.Deserialize<List<PoiDto>>(json, JsonSerializerOptions.Web) ?? []);
    }

    /// <summary>Downloads every published place and saves it for offline use. Returns null when the server cannot be reached.</summary>
    public async Task<IReadOnlyList<PoiDto>?> DownloadAsync()
    {
        try
        {
            var pois = await http.GetFromJsonAsync<List<PoiDto>>(ApiRoutes.Pois) ?? [];
            await database.SavePoisJsonAsync(JsonSerializer.Serialize(pois, JsonSerializerOptions.Web));
            return InChosenLanguage(pois);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            return null;
        }
    }

    private static IReadOnlyList<PoiDto> InChosenLanguage(List<PoiDto> pois) =>
        AppSettings.Language == Languages.English ? pois.Select(EnglishNames.Of).ToList() : pois;
}
