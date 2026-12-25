using GeoGuide.Shared;

namespace GeoGuide.Cms.ViewModels;

public record PlacePageViewModel(PoiDto Poi, Narration Narration, string Language, bool AppIsMissing)
{
    /// <summary>Interface text in the language of the visitor.</summary>
    public string Text(string vietnamese, string english) => Language == Languages.English ? english : vietnamese;
}
