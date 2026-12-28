using System.Text.Json;
using GeoGuide.Mobile.Features.ThenNow;
using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.Map;

/// <summary>Opens the old and recent photos from the top of the list of places.</summary>
public partial class MapPage
{
    private async void OnThenNowTapped(object? sender, TappedEventArgs e)
    {
        await using var stream = await FileSystem.OpenAppPackageFileAsync("then-now/then-now.json");
        var pairs = await JsonSerializer.DeserializeAsync<List<ThenNowPair>>(stream, JsonSerializerOptions.Web) ?? [];
        if (pairs.Count > 0 && Navigation.ModalStack.Count == 0)
        {
            await Navigation.PushModalAsync(new ThenNowPage(pairs));
        }
    }
}
