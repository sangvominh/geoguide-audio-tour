using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.Stamps;

/// <summary>All stamps: the earned ones first, the newest at the top, then pale ones for the places still to be heard.</summary>
public partial class JournalPage : ContentPage
{
    private readonly Func<PoiDto, Task> _open;

    /// <param name="pois">Every place the app knows, in the order to show those without a stamp.</param>
    /// <param name="heard">Stories heard to the end.</param>
    /// <param name="open">Shows the stories of a place, after this page has closed.</param>
    public JournalPage(IReadOnlyList<PoiDto> pois, IReadOnlyCollection<Stamp> stamps, IReadOnlySet<Guid> heard, Func<PoiDto, Task> open)
    {
        _open = open;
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
            .Select(stamp => new JournalItem(places.GetValueOrDefault(stamp.PoiId), stamp, heard))
            .Concat(missing.Select(poi => new JournalItem(poi, null, heard)))
            .ToList();
    }

    private async void OnStampTapped(object? sender, TappedEventArgs e)
    {
        // A place that is no longer on the server has only its stamp left.
        if (IsEnabled && ((JournalItem)((BindableObject)sender!).BindingContext).Poi is { } poi)
        {
            IsEnabled = false;
            await Navigation.PopModalAsync();
            await _open(poi);
        }
    }

    private async void OnCloseClicked(object? sender, EventArgs e)
    {
        IsEnabled = false;
        await Navigation.PopModalAsync();
    }
}

/// <summary>One stamp in the journal. At least one of the two is given.</summary>
public sealed class JournalItem(PoiDto? poi, Stamp? stamp, IReadOnlySet<Guid> heard)
{
    public PoiDto? Poi { get; } = poi;

    public string Name { get; } = poi?.Name ?? stamp!.Name;

    public StampArt Art { get; } = StampPictures.For(
        poi?.Id ?? stamp!.PoiId, poi?.Name ?? stamp!.Name, poi?.CategoryLabel ?? string.Empty);

    public string? Date { get; } = stamp is null ? null : AppText.StampDate(stamp.EarnedAt);

    public string Status { get; } = stamp is null ? AppText.NotHeardYet : StatusOf(poi, stamp, heard);

    private static string StatusOf(PoiDto? poi, Stamp stamp, IReadOnlySet<Guid> heard)
    {
        var where = stamp.OnSite ? AppText.HeardOnSite : AppText.HeardFromAfar;
        return poi?.Stories.Count > 1
            ? $"{where} • {AppText.StoriesHeard(poi.Stories.Count(story => heard.Contains(story.Id)), poi.Stories.Count)}"
            : where;
    }
}
