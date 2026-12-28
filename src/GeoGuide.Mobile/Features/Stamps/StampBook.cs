using System.Globalization;
using GeoGuide.Mobile.Features.Location;
using GeoGuide.Mobile.Features.Sync;
using GeoGuide.Shared;

namespace GeoGuide.Mobile.Features.Stamps;

/// <summary>
/// Remembers on the phone which stories the visitor has heard to the end.
/// The first one of a place earns the stamp of that place.
/// </summary>
public sealed class StampBook
{
    /// <summary>An older position says little about where the visitor is now.</summary>
    private static readonly TimeSpan PositionLifetime = TimeSpan.FromMinutes(2);

    private readonly LocalDatabase _database;
    private readonly Lazy<Task<StampAlbum>> _album;
    private readonly Lazy<Task<HashSet<Guid>>> _heard;
    private Position? _position;
    private DateTimeOffset _positionAt;

    public StampBook(LocalDatabase database, LocationTracker tracker)
    {
        _database = database;
        _album = new Lazy<Task<StampAlbum>>(LoadAsync);
        _heard = new Lazy<Task<HashSet<Guid>>>(async () =>
            (await database.GetHeardStoriesAsync()).Select(story => Guid.Parse(story.StoryId)).ToHashSet());
        tracker.Updated += (_, position) =>
        {
            _position = position;
            _positionAt = DateTimeOffset.UtcNow;
        };
    }

    /// <summary>Raised on the main thread when the visitor has earned a stamp.</summary>
    public event EventHandler<Stamp>? Earned;

    public async Task<IReadOnlyCollection<Stamp>> GetAsync() => (await _album.Value).Stamps;

    public async Task<IReadOnlySet<Guid>> GetHeardStoriesAsync() => await _heard.Value;

    /// <summary>Whether a narration that starts now is heard at the place itself. Its QR code hangs there.</summary>
    public bool IsOnSite(PoiDto poi, string triggerType) => triggerType != TriggerTypes.Manual
        || (_position is { } position
            && DateTimeOffset.UtcNow - _positionAt < PositionLifetime
            && !(position.AccuracyMeters > AutoPlayRule.WorstUsableAccuracyMeters)
            && GeoDistance.Meters(position.Latitude, position.Longitude, poi.Latitude, poi.Longitude) <= poi.TriggerRadiusMeters);

    /// <summary>Call from the main thread when a story of this place was heard to the end.</summary>
    public async Task AddListenAsync(PoiDto poi, Guid storyId, bool onSite)
    {
        if ((await _heard.Value).Add(storyId))
        {
            await _database.SaveHeardStoryAsync(storyId);
        }

        if ((await _album.Value).AddListen(poi, onSite, DateTimeOffset.Now) is not { } stamp)
        {
            return;
        }

        await _database.SaveStampAsync(new SavedStamp
        {
            PoiId = stamp.PoiId.ToString(),
            Name = stamp.Name,
            EarnedAt = stamp.EarnedAt.ToString("O", CultureInfo.InvariantCulture),
            OnSite = stamp.OnSite
        });
        Earned?.Invoke(this, stamp);
    }

    private async Task<StampAlbum> LoadAsync() => new((await _database.GetStampsAsync()).Select(saved => new Stamp(
        Guid.Parse(saved.PoiId),
        saved.Name,
        DateTimeOffset.Parse(saved.EarnedAt, CultureInfo.InvariantCulture),
        saved.OnSite)));
}
