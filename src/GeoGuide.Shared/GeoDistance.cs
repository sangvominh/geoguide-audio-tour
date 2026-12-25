namespace GeoGuide.Shared;

public static class GeoDistance
{
    private const double EarthRadiusMeters = 6_371_000;

    public static double Meters(double fromLatitude, double fromLongitude, double toLatitude, double toLongitude)
    {
        var fromLat = double.DegreesToRadians(fromLatitude);
        var toLat = double.DegreesToRadians(toLatitude);
        var sinLat = Math.Sin((toLat - fromLat) / 2);
        var sinLng = Math.Sin(double.DegreesToRadians(toLongitude - fromLongitude) / 2);

        var a = sinLat * sinLat + Math.Cos(fromLat) * Math.Cos(toLat) * sinLng * sinLng;
        return EarthRadiusMeters * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    }
}
