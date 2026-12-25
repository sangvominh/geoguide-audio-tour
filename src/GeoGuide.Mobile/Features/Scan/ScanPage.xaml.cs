using GeoGuide.Shared;
using ZXing.Net.Maui;

namespace GeoGuide.Mobile.Features.Scan;

/// <summary>Shows the camera until it sees the QR code of a place, then hands that place to the map.</summary>
public partial class ScanPage : ContentPage
{
    private readonly PlaceLinkInbox _links;
    private bool _isClosing;

    public ScanPage(PlaceLinkInbox links)
    {
        InitializeComponent();
        _links = links;
        Camera.Options = new BarcodeReaderOptions { Formats = BarcodeFormat.QrCode, AutoRotate = true, TryHarder = true };
        HintLabel.Text = AppText.ScanHint;
        TitleLabel.Text = AppText.Scan;
        SemanticProperties.SetDescription(BackButton, AppText.Back);
    }

    protected override void OnDisappearing()
    {
        Camera.IsDetecting = false;
        base.OnDisappearing();
    }

    /// <summary>Raised on a background thread, several times a second while a code is in view.</summary>
    private void OnBarcodesDetected(object? sender, BarcodeDetectionEventArgs e)
    {
        var place = e.Results.Select(result => PlaceLink.Parse(result.Value)).FirstOrDefault(id => id is not null);
        Dispatcher.Dispatch(async () =>
        {
            if (_isClosing)
            {
                return;
            }

            if (place is not { } poiId)
            {
                HintLabel.Text = AppText.OtherCode;
                return;
            }

            await CloseAsync();
            _links.Add(poiId);
        });
    }

    private async void OnBackClicked(object? sender, EventArgs e) => await CloseAsync();

    private async Task CloseAsync()
    {
        if (!_isClosing)
        {
            _isClosing = true;
            await Navigation.PopModalAsync();
        }
    }
}
