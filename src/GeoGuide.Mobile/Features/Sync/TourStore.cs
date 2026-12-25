using System.Net.Http.Json;
using System.Text.Json;
using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.Sync;

/// <summary>Provides the tours: at once from the phone, then from the server when it answers.</summary>
public sealed class TourStore(HttpClient http, LocalDatabase database)
{
    public async Task<IReadOnlyList<TourDto>> LoadSavedAsync()
    {
        var json = await database.GetToursJsonAsync();
        return json is null ? [] : JsonSerializer.Deserialize<List<TourDto>>(json, JsonSerializerOptions.Web) ?? [];
    }

    /// <summary>Downloads every published tour and saves it for offline use. Returns null when the server cannot be reached.</summary>
    public async Task<IReadOnlyList<TourDto>?> DownloadAsync()
    {
        try
        {
            var tours = await http.GetFromJsonAsync<List<TourDto>>(ApiRoutes.Tours) ?? [];
            await database.SaveToursJsonAsync(JsonSerializer.Serialize(tours, JsonSerializerOptions.Web));
            return tours;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            return null;
        }
    }
}
