using System;

public readonly struct GeoCoordinate
{
    public double Latitude { get; }
    public double Longitude { get; }

    public GeoCoordinate(double latitude, double longitude)
    {
        Latitude = Math.Clamp(latitude, -90, 90);
        Longitude = Math.Clamp(longitude, -180, 180);
    }

    public double DistanceTo(GeoCoordinate other)
    {
        double dy = Latitude - other.Latitude;
        double dx = Longitude - other.Longitude;
        return Math.Sqrt(dy * dy + dx * dx) * 111.0;
    }

    public override string ToString() => $"({Latitude:F4}°, {Longitude:F4}°)";
}
