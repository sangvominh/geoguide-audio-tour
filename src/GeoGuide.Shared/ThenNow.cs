namespace GeoGuide.Shared;

/// <summary>An old and a recent photo of the same place. Both ship with the app, so they work offline.</summary>
public sealed record ThenNowPair
{
    /// <summary>The place in the app that the photos belong to, if it has one.</summary>
    public Guid? PoiId { get; init; }
    public string NameVi { get; init; } = string.Empty;
    public string NameEn { get; init; } = string.Empty;

    /// <summary>What to look for in the two photos.</summary>
    public string TextVi { get; init; } = string.Empty;
    public string TextEn { get; init; } = string.Empty;
    public ThenNowPhoto Then { get; init; } = new();
    public ThenNowPhoto Now { get; init; } = new();
}

/// <summary>A photo with the credit that its license asks for.</summary>
public sealed record ThenNowPhoto
{
    /// <summary>File name in Resources/Raw/then-now.</summary>
    public string File { get; init; } = string.Empty;

    /// <summary>A year, or a range when the exact year is unknown.</summary>
    public string Year { get; init; } = string.Empty;
    public string Author { get; init; } = string.Empty;
    public string License { get; init; } = string.Empty;

    /// <summary>The page the photo was taken from, which states its license.</summary>
    public string SourceUrl { get; init; } = string.Empty;
}
