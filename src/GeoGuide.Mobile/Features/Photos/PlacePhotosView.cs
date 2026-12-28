using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.Photos;

/// <summary>
/// The old and the recent photo on the page of a place; a tap opens them large. Takes no room without both photos.
/// </summary>
public sealed class PlacePhotosView : ContentView
{
    public static readonly BindableProperty PoiProperty = BindableProperty.Create(
        nameof(Poi), typeof(PoiDto), typeof(PlacePhotosView),
        propertyChanged: (view, _, value) => ((PlacePhotosView)view).Show((PoiDto?)value));

    public PlacePhotosView()
    {
        IsVisible = false;
    }

    public PoiDto? Poi
    {
        get => (PoiDto?)GetValue(PoiProperty);
        set => SetValue(PoiProperty, value);
    }

    private void Show(PoiDto? poi)
    {
        var photos = poi is null ? null : PlacePhotos.For(poi.Id);
        IsVisible = photos is { Then: not null, Now: not null };
        if (!IsVisible)
        {
            Content = null;
            return;
        }

        var preview = new PhotoCompareView { CanDrag = false };
        preview.Show(photos!.Then!, photos.Now!);
        // Wide photos fill the preview; a tall one is cut to a square, so that a tower keeps its top.
        var shape = Math.Clamp(photos!.Then!.WidthPerHeight, 1, 1.5);
        preview.SizeChanged += (_, _) => preview.HeightRequest = preview.Width / shape;

        var button = new Button { Text = AppText.ComparePhotos };
        button.Clicked += OnOpen;
        var tap = new TapGestureRecognizer();
        tap.Tapped += OnOpen;

        // The photos let touches through, so the tap is on what lies behind them.
        var frame = new Grid { preview };
        frame.GestureRecognizers.Add(tap);
        Content = new VerticalStackLayout { Spacing = 8, Children = { frame, button } };
    }

    private async void OnOpen(object? sender, EventArgs e)
    {
        // A double tap must not open the photos twice.
        if (Poi is { } poi && PlacePhotos.For(poi.Id) is { Then: not null, Now: not null } photos
            && Navigation.ModalStack.LastOrDefault() is not ComparePage)
        {
            await Navigation.PushModalAsync(new ComparePage(poi.Name, photos));
        }
    }
}
