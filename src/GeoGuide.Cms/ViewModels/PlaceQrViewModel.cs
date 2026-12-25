namespace GeoGuide.Cms.ViewModels;

/// <summary>One printed card. Svg is the QR code as an image that stays sharp at any size.</summary>
public record PlaceQrCard(string Name, string Url, string Svg);

public record PlaceQrViewModel(IReadOnlyList<PlaceQrCard> Cards, bool IsSinglePlace);
