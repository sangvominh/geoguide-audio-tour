namespace GeoGuide.Shared;

/// <summary>
/// The Saigon River where it passes the city centre. The bank of Thu Thiem is a few hundred meters from the centre
/// in a straight line, but several kilometers on foot.
/// </summary>
public static class SaigonRiver
{
    /// <summary>The middle of the river, from OpenStreetMap (ODbL), from south to north.</summary>
    private static readonly (double Latitude, double Longitude)[] Middle =
    [
        (10.7462, 106.7442), (10.7539, 106.7467), (10.7622, 106.7527), (10.7671, 106.7523), (10.7741, 106.7474),
        (10.7776, 106.7400), (10.7756, 106.7360), (10.7731, 106.7351), (10.7655, 106.7344), (10.7626, 106.7335),
        (10.7598, 106.7301), (10.7591, 106.7243), (10.7595, 106.7222), (10.7613, 106.7172), (10.7634, 106.7133),
        (10.7657, 106.7103), (10.7694, 106.7084), (10.7714, 106.7079), (10.7773, 106.7086), (10.7811, 106.7100),
        (10.7824, 106.7110), (10.7854, 106.7153), (10.7864, 106.7202), (10.7886, 106.7237), (10.7900, 106.7249),
        (10.7943, 106.7269), (10.7993, 106.7270), (10.8056, 106.7235), (10.8099, 106.7221), (10.8142, 106.7234)
    ];

    /// <summary>True when the straight line between two points crosses the river.</summary>
    public static bool IsBetween(double fromLatitude, double fromLongitude, double toLatitude, double toLongitude)
    {
        var from = (fromLatitude, fromLongitude);
        var to = (toLatitude, toLongitude);
        return Middle.Zip(Middle.Skip(1), (start, end) =>
            IsLeft(from, to, start) != IsLeft(from, to, end) && IsLeft(start, end, from) != IsLeft(start, end, to)).Any(crosses => crosses);
    }

    /// <summary>On which side of the line from a to b the point is. The earth is flat enough within a city.</summary>
    private static bool IsLeft(
        (double Latitude, double Longitude) a, (double Latitude, double Longitude) b, (double Latitude, double Longitude) point) =>
        (b.Longitude - a.Longitude) * (point.Latitude - a.Latitude) > (b.Latitude - a.Latitude) * (point.Longitude - a.Longitude);
}
