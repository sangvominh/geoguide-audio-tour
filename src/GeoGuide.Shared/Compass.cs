namespace GeoGuide.Shared;

/// <summary>Clockwise from north, in steps of 45 degrees.</summary>
public enum CompassDirection
{
    North,
    NorthEast,
    East,
    SouthEast,
    South,
    SouthWest,
    West,
    NorthWest
}

public static class Compass
{
    /// <summary>The direction from the first position to the second.</summary>
    public static CompassDirection Direction(double fromLatitude, double fromLongitude, double toLatitude, double toLongitude)
    {
        // Within a city the earth is flat; a degree of longitude is only shorter than one of latitude.
        var north = toLatitude - fromLatitude;
        var east = (toLongitude - fromLongitude) * Math.Cos(fromLatitude * Math.PI / 180);
        var degrees = Math.Atan2(east, north) * 180 / Math.PI;
        return (CompassDirection)(((int)Math.Round(degrees / 45) + 8) % 8);
    }
}
