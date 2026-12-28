using GeoGuide.Mobile.Features.Map;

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
        var search = e.NewTextValue?.Trim() ?? string.Empty;
        PlaceList.ItemsSource = _items
            .Where(item => item.Name.Contains(search, StringComparison.CurrentCultureIgnoreCase)
                || item.Poi.CategoryLabel.Contains(search, StringComparison.CurrentCultureIgnoreCase))
            .ToList();
    }

    private async void OnPlaceTapped(object? sender, TappedEventArgs e) => await _open((PoiListItem)((Grid)sender!).BindingContext);

    private async void OnPlayClicked(object? sender, EventArgs e) => await _togglePlaying((PoiListItem)((Button)sender!).BindingContext);

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        BackButton.IsEnabled = false;
        await Navigation.PopModalAsync();
    }
}
