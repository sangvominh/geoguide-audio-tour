using GeoGuide.Cms.Models;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace GeoGuide.Cms.Web;

/// <summary>
/// Keeps the answer that the app downloads in memory, so that many visitors at once cost one database query.
/// Saving a place or a tour clears it, so the app still receives a change at once.
/// </summary>
public sealed class AppContentCache(IOutputCacheStore store) : SaveChangesInterceptor
{
    public const string Policy = "app-content";

    public static void Configure(OutputCacheOptions options) =>
        options.AddPolicy(Policy, policy => policy
            .Tag(Policy)
            // Also covers changes made directly in the database.
            .Expire(TimeSpan.FromMinutes(1))
            // Otherwise every made-up query or host name would be stored as another copy.
            .SetVaryByQuery([])
            .SetVaryByHost(false));

    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        if (eventData.Context!.ChangeTracker.Entries()
            .Any(entry => entry.Entity is Poi or PoiAudio or PoiStory or Tour or TourPoiMapping))
        {
            // The change is saved, so clear the old answer even if the browser has gone.
            await store.EvictByTagAsync(Policy, CancellationToken.None);
        }

        return result;
    }
}
