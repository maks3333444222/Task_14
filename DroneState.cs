using System;

public struct DroneState
{
    private int _batteryPercent;

    public int DroneId { get; }
    public GeoCoordinate Position { get; set; }
    public Vector3D Velocity { get; set; }
    public int BatteryPercent
    {
        get => _batteryPercent;
        set => _batteryPercent = Math.Clamp(value, 0, 100);
    }
    public bool IsGrounded => Position.Latitude == 0 && Position.Longitude == 0;

    // Остаток времени учитывается при следующем шаге полёта.
    internal double BatterySeconds { get; set; }

    public DroneState(int id, GeoCoordinate position, Vector3D velocity, int battery)
    {
        DroneId = id;
        Position = position;
        Velocity = velocity;
        BatteryPercent = battery;
        BatterySeconds = 0;
    }
}
