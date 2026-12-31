using System.Net.Http.Json;
using System.Text.Json;
using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.Sync;

/// <summary>Provides the tours: at once from the phone, then from the server when it answers.</summary>
public sealed class TourStore(HttpClient http, LocalDatabase database)
{
    /// <summary>The tours saved last time, or the ones shipped with the app on the first run.</summary>
    public async Task<IReadOnlyList<TourDto>> LoadSavedAsync()
    {
        var json = await database.GetToursJsonAsync();
        if (json is null)
        {
            await using var stream = await FileSystem.OpenAppPackageFileAsync("tour-fallback.json");
            using var reader = new StreamReader(stream);
            json = await reader.ReadToEndAsync();
        }

        return InChosenLanguage(JsonSerializer.Deserialize<List<TourDto>>(json, JsonSerializerOptions.Web) ?? []);
    }

    /// <summary>Downloads every published tour and saves it for offline use. Returns null when the server cannot be reached.</summary>
    public async Task<IReadOnlyList<TourDto>?> DownloadAsync()
    {
        try
        {
            var tours = await http.GetFromJsonAsync<List<TourDto>>(ApiRoutes.Tours) ?? [];
            await database.SaveToursJsonAsync(JsonSerializer.Serialize(tours, JsonSerializerOptions.Web));
            return InChosenLanguage(tours);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            return null;
        }
    }

    private static IReadOnlyList<TourDto> InChosenLanguage(List<TourDto> tours) =>
        AppSettings.Language == Languages.English ? tours.Select(EnglishNames.Of).ToList() : tours;
}
