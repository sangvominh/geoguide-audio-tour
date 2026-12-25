using GeoGuide.Mobile.Features.Scan;
using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.Map;

/// <summary>Reads a place aloud after its QR code was scanned. Works without GPS and without a network.</summary>
public partial class MapPage
{
    private async void OnScanClicked(object? sender, EventArgs e)
    {
        if (await Permissions.RequestAsync<Permissions.Camera>() == PermissionStatus.Granted)
        {
            if (Navigation.ModalStack.Count == 0)
            {
                await Navigation.PushModalAsync(new ScanPage(_links));
            }
        }
        else if (await DisplayAlertAsync(AppText.Scan, AppText.NeedCamera, AppText.OpenSettings, AppText.Close))
        {
            AppInfo.ShowSettingsUI();
        }
    }

    private async Task PlayScannedAsync(Guid poiId)
    {
        var poi = FindPlace(poiId);
        if (poi is null)
        {
            // The place may be newer than the ones saved on this phone.
            ShowPlayer(AppText.Loading);
            var isOnline = await DownloadAsync();
            poi = FindPlace(poiId);
            if (poi is null)
            {
                await DisplayAlertAsync(AppText.Scan, isOnline ? AppText.UnknownPlace : AppText.PlaceNotSaved, AppText.Close);
                return;
            }
        }

        _map.CenterOn(poi.Latitude, poi.Longitude);
        await PlayAsync(poi, TriggerTypes.Qr);
    }

    private PoiDto? FindPlace(Guid poiId) => _items.FirstOrDefault(item => item.Poi.Id == poiId)?.Poi;
}
