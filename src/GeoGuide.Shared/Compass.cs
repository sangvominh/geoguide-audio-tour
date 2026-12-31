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
    public static CompassDirection Direction(double fromLatitude, double fromLongitude, double toLatitude, double toLongitude) =>
        (CompassDirection)((int)Math.Round(Degrees(fromLatitude, fromLongitude, toLatitude, toLongitude) / 45) % 8);

    /// <summary>The same as an angle, clockwise from north, from 0 to 360.</summary>
    public static double Degrees(double fromLatitude, double fromLongitude, double toLatitude, double toLongitude)
    {
        // Within a city the earth is flat; a degree of longitude is only shorter than one of latitude.
        var north = toLatitude - fromLatitude;
        var east = (toLongitude - fromLongitude) * Math.Cos(fromLatitude * Math.PI / 180);
        return (Math.Atan2(east, north) * 180 / Math.PI + 360) % 360;
    }
}
