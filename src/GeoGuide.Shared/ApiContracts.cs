using System.Text.Json.Serialization;

namespace GeoGuide.Shared;

/// <summary>Paths of the API that the app calls. The server uses the same constants for its routes.</summary>
public static class ApiRoutes
{
    public const string Pois = "api/v1/pois";
    public const string Tours = "api/v1/tours";
    public const string PlaybackLogs = "api/v1/playback-logs";
}

/// <summary>A place on the map, with everything the app needs to narrate it offline.</summary>
public sealed record PoiDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;

    /// <summary>The Vietnamese name while <see cref="Name"/> is in English; null otherwise. Only used inside the app.</summary>
    [JsonIgnore]
    public string? LocalName { get; init; }

    public string Description { get; init; } = string.Empty;
    public double Latitude { get; init; }
    public double Longitude { get; init; }
    public int TriggerRadiusMeters { get; init; }
    public int CooldownMinutes { get; init; }
    public int Priority { get; init; }
    public string CategoryLabel { get; init; } = string.Empty;
    public IReadOnlyList<PoiContentDto> Contents { get; init; } = [];

    /// <summary>True stories about the place, in the order to tell them. Empty when there is only the introduction.</summary>
    public IReadOnlyList<StoryDto> Stories { get; init; } = [];

    /// <summary>Where the introduction and the position come from.</summary>
    public IReadOnlyList<SourceDto> Sources { get; init; } = [];
}

/// <summary>A short true story about a place.</summary>
public sealed record StoryDto
{
    /// <summary>Never changes, so the phone can remember which stories were heard.</summary>
    public Guid Id { get; init; }
    public IReadOnlyList<StoryTextDto> Texts { get; init; } = [];
    public IReadOnlyList<SourceDto> Sources { get; init; } = [];
}

/// <summary>A story in one language.</summary>
public sealed record StoryTextDto
{
    public string LanguageCode { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Script { get; init; } = string.Empty;
}

/// <summary>A page that a text or a position was taken from. Visitors see it, so they can check it themselves.</summary>
public sealed record SourceDto
{
    /// <summary>Who published it, such as "Wikipedia".</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Title of the page.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Empty when the information did not come from a web page.</summary>
    public string Url { get; init; } = string.Empty;

    /// <summary>The day the page was read. It may have changed since.</summary>
    public DateOnly AccessedOn { get; init; }

    /// <summary>One of <see cref="SourceUses"/>.</summary>
    public string Use { get; init; } = SourceUses.Content;
}

public static class SourceUses
{
    public const string Content = "content";
    public const string Location = "location";
}

/// <summary>Narration in one language: a script for the phone to read, a recording, or both.</summary>
public sealed record PoiContentDto
{
    public string LanguageCode { get; init; } = string.Empty;
    public string? Script { get; init; }
    public string? AudioUrl { get; init; }
}

/// <summary>A walk along several places. The places themselves come from <see cref="ApiRoutes.Pois"/>.</summary>
public sealed record TourDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;

    /// <summary>In walking order.</summary>
    public IReadOnlyList<Guid> PoiIds { get; init; } = [];
}

public sealed record PlaybackLogDto
{
    /// <summary>Created by the app, so that sending the same log again does not count it twice.</summary>
    public Guid Id { get; init; }
    public Guid PoiId { get; init; }
    public DateTimeOffset PlayedAt { get; init; }
    public string TriggerType { get; init; } = TriggerTypes.Manual;
    public int DurationSeconds { get; init; }
    public string DeviceId { get; init; } = string.Empty;
}

public static class TriggerTypes
{
    public const string Gps = "gps";
    public const string Manual = "manual";
    public const string Qr = "qr";
}
