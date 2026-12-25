namespace GeoGuide.Mobile.Features.Scan;

/// <summary>
/// Hands a scanned place to the map. A code can also start the app, so the place waits here until the map is ready.
/// Use from the main thread.
/// </summary>
public sealed class PlaceLinkInbox
{
    private Guid? _waiting;
    private Action<Guid>? _open;

    public void Add(Guid poiId)
    {
        if (_open is null)
        {
            _waiting = poiId;
        }
        else
        {
            _open(poiId);
        }
    }

    /// <summary>Called by the map when it can show places.</summary>
    public void Listen(Action<Guid> open)
    {
        _open = open;
        if (_waiting is { } poiId)
        {
            _waiting = null;
            open(poiId);
        }
    }

    /// <summary>Called when Android creates the screen again, before the new map is ready.</summary>
    public void StopListening() => _open = null;
}
