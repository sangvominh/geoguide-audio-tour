using GeoGuide.Mobile.Features.Map;
using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.Places;

/// <summary>Every place, nearest first, with a search box. The main screen only has room for a few.</summary>
public partial class PlacesPage : ContentPage
{
    private readonly IReadOnlyList<PoiListItem> _items;
    private readonly Func<PoiListItem, Task> _open;
    private readonly Func<PoiListItem, Task> _togglePlaying;

    /// <param name="items">The items of the main screen, which keep their distance and player state up to date.</param>
    public PlacesPage(IReadOnlyList<PoiListItem> items, Func<PoiListItem, Task> open, Func<PoiListItem, Task> togglePlaying)
    {
        InitializeComponent();
        _items = items;
        _open = open;
        _togglePlaying = togglePlaying;

        TitleLabel.Text = AppText.AllPlaces;
        SearchEntry.Placeholder = AppText.Search;
        EmptyLabel.Text = AppText.NoPlaces;
        PlaceList.ItemsSource = items;
        SemanticProperties.SetDescription(BackButton, AppText.Back);
    }

    private void OnSearchChanged(object? sender, TextChangedEventArgs e)
    {
        PlaceList.ItemsSource = _items
            .Where(item => PlaceSearch.Matches(
                e.NewTextValue,
                [item.Name, item.Poi.LocalName, item.Poi.CategoryLabel, AppText.Category(item.Poi.CategoryLabel), .. item.StoryTitles]))
            .ToList();
    }

    private async void OnPlaceTapped(object? sender, TappedEventArgs e)
    {
        // Otherwise the keyboard is still there after the visitor comes back.
        SearchEntry.Unfocus();
        await _open((PoiListItem)((Grid)sender!).BindingContext);
    }

    private async void OnPlayClicked(object? sender, EventArgs e) => await _togglePlaying((PoiListItem)((Button)sender!).BindingContext);

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        BackButton.IsEnabled = false;
        await Navigation.PopModalAsync();
    }
}
