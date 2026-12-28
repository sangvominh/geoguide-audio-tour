using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.Stamps;

/// <summary>All stamps: the earned ones first, the newest at the top, then pale ones for the places still to be heard.</summary>
public partial class JournalPage : ContentPage
{
    /// <param name="pois">Every place the app knows, in the order to show those without a stamp.</param>
    public JournalPage(IReadOnlyList<PoiDto> pois, IReadOnlyCollection<Stamp> stamps)
    {
        InitializeComponent();
        TitleLabel.Text = AppText.Journal;
        HintLabel.Text = AppText.JournalHint;
        SemanticProperties.SetDescription(CloseButton, AppText.Back);

        var places = pois.ToDictionary(poi => poi.Id);
        var earned = stamps.ToDictionary(stamp => stamp.PoiId);
        var missing = pois.Where(poi => !earned.ContainsKey(poi.Id)).ToList();

        CountLabel.Text = AppText.StampCount(earned.Count, earned.Count + missing.Count);
        StampList.ItemsSource = stamps
            .OrderByDescending(stamp => stamp.EarnedAt)
            .Select(stamp => new JournalItem(places.GetValueOrDefault(stamp.PoiId), stamp))
            .Concat(missing.Select(poi => new JournalItem(poi, null)))
            .ToList();
    }

    private async void OnCloseClicked(object? sender, EventArgs e)
    {
        IsEnabled = false;
        await Navigation.PopModalAsync();
    }
}

/// <summary>One stamp in the journal. At least one of the two is given.</summary>
public sealed class JournalItem(PoiDto? poi, Stamp? stamp)
{
    public string Name { get; } = poi?.Name ?? stamp!.Name;

    public StampArt Art { get; } = StampPictures.For(
        poi?.Id ?? stamp!.PoiId, poi?.Name ?? stamp!.Name, poi?.CategoryLabel ?? string.Empty);

    public string? Date { get; } = stamp is null ? null : AppText.StampDate(stamp.EarnedAt);

    public string Status { get; } = stamp switch
    {
        null => AppText.NotHeardYet,
        { OnSite: true } => AppText.HeardOnSite,
        _ => AppText.HeardFromAfar
    };
}
