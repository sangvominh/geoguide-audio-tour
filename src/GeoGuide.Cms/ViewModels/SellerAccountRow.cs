namespace GeoGuide.Cms.ViewModels;

public sealed record SellerAccountRow(
    string Id, string Email, string OwnerName, string? ShopName, int PlaceCount, int ShownPlaceCount, bool IsLocked);
