using System;

public static class TelemetryProcessor
{
    public static void ApplyDrift(DroneState drone, Vector3D wind)
    {
        // Изменяем локальную копию DroneState.
        ApplyDriftCorrect(ref drone, wind);
    }

    public static void ApplyDriftCorrect(ref DroneState drone, Vector3D wind)
    {
        // Автосвойство возвращает копию Vector3D. Записываем её обратно.
        Vector3D velocity = drone.Velocity;
        velocity.Add(wind);
        drone.Velocity = velocity;
    }

    public static void SimulateFlightStep(ref DroneState drone, double timeSeconds)
    {
        if (!double.IsFinite(timeSeconds) || timeSeconds < 0)
            throw new ArgumentOutOfRangeException(nameof(timeSeconds));

        double seconds = drone.BatterySeconds + timeSeconds;
        int spent = (int)Math.Min(drone.BatteryPercent, Math.Floor(seconds / 5));
        drone.BatteryPercent -= spent;
        drone.BatterySeconds = seconds % 5;

        double latitude = drone.Position.Latitude + drone.Velocity.Y * timeSeconds / 111000.0;
        double longitude = drone.Position.Longitude + drone.Velocity.X * timeSeconds / 111000.0;
        drone.Position = new GeoCoordinate(latitude, longitude);
    }

    public static void PrintTelemetry(in DroneState drone)
    {
        Console.WriteLine($"Борт {drone.DroneId}: {drone.Position} | {drone.Velocity.Length:F1} м/с | заряд {drone.BatteryPercent}%");
    }
}
