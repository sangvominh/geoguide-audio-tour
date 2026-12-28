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
        // A link can arrive while the page of another place or the list of tours is open.
        while (Navigation.ModalStack.Count > 0)
        {
            await Navigation.PopModalAsync(false);
        }

        var poi = FindPlace(poiId);
        if (poi is null)
        {
            // The place may be newer than the ones saved on this phone.
            PlayerNotice.Show(AppText.FindingPlace);
            await DownloadAsync();
            PlayerNotice.Show(null);

            poi = FindPlace(poiId);
            if (poi is null)
            {
                var reason = _failedDownloads > 0 ? AppText.PlaceNotSaved : AppText.UnknownPlace;
                await DisplayAlertAsync(AppText.Scan, reason, AppText.Close);
                return;
            }
        }

        _map.CenterOn(poi.Latitude, poi.Longitude);
        await _player.PlayAsync(poi, TriggerTypes.Qr);
    }

    /// <summary>Also finds places that are not a stop of the current tour.</summary>
    private PoiDto? FindPlace(Guid poiId) => _pois.FirstOrDefault(poi => poi.Id == poiId);
}
