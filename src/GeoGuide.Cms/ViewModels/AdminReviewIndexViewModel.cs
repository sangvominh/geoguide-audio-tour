using GeoGuide.Cms.Models;

namespace GeoGuide.Cms.ViewModels;

public class AdminReviewIndexViewModel
{
    public IReadOnlyList<PendingPoi> PendingPois { get; set; } = [];
    public IReadOnlyList<Poi> RecentPois { get; set; } = [];
}

/// <param name="SpokenText">What the phone reads in Vietnamese once the place is approved.</param>
/// <param name="HasOwnNarration">The phone reads a narration written by an admin instead of the seller's text.</param>
public sealed record PendingPoi(Poi Poi, string SpokenText, bool HasOwnNarration);
