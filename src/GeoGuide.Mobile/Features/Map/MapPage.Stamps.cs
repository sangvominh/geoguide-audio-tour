using GeoGuide.Mobile.Features.Stamps;
using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.Map;

/// <summary>Shows new stamps on the map and opens the journal.</summary>
public partial class MapPage
{
    /// <summary>Earned while another page or app was in front.</summary>
    private Stamp? _unseenStamp;

    private bool _isHidden;

    private void OnStampEarned(Stamp stamp)
    {
        _unseenStamp = stamp;
        ShowNewStamp();
        _ = ShowStampCountAsync();
    }

    private void ShowNewStamp()
    {
        if (_unseenStamp is { } stamp && !_isHidden && Navigation.ModalStack.Count == 0)
        {
            _unseenStamp = null;
            var category = FindPlace(stamp.PoiId)?.CategoryLabel ?? string.Empty;
            _ = StampPopup.ShowAsync(StampPictures.For(stamp.PoiId, stamp.Name, category), stamp.EarnedAt);
        }
    }

    private async Task ShowStampCountAsync()
    {
        var count = (await _stamps.GetAsync()).Count;
        JournalButton.Text = count.ToString();
        SemanticProperties.SetDescription(JournalButton, $"{AppText.Journal}: {count}");
    }

    private async void OnJournalClicked(object? sender, EventArgs e)
    {
        var stamps = await _stamps.GetAsync();
        var heard = await _stamps.GetHeardStoriesAsync();

        // A double tap must not open the journal twice.
        if (Navigation.ModalStack.Count == 0)
        {
            await Navigation.PushModalAsync(new JournalPage(_pois, stamps, heard, ShowPlaceAsync));
        }
    }
}
