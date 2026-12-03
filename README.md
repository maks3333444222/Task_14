# Prakt-14 — Телеметрия дронов

Практическая работа №14 «Структуры и типы значений в C#».

Консольная программа моделирует три шага полёта трёх дронов и выводит их координаты, скорость и заряд. На структурах Vector3D, GeoCoordinate и DroneState показаны копирование значений, передача аргументов по значению и через ref, чтение через in, а также упаковка и распаковка.

## Исходный код

### Program.cs

```csharp
using System;

class Program
{
    static void Main()
    {
        
        Console.WriteLine("1. Копирование вектора");
        Vector3D v1 = new Vector3D(10, 20, 30);
        Vector3D v2 = v1;
        v2.X = 999;
        Console.WriteLine($"v1 = {v1}\nv2 = {v2}");

        Console.WriteLine("\n2. Передача дрона по значению и по ссылке");
        DroneState drone = new DroneState(101, new GeoCoordinate(55.7558, 37.6173),
            new Vector3D(15, 0, 5), 100);
        Vector3D wind = new Vector3D(5, 5, 0);
        Console.WriteLine($"До ветра:     {drone.Velocity}");
        TelemetryProcessor.ApplyDrift(drone, wind);
        Console.WriteLine($"По значению:  {drone.Velocity}");
        TelemetryProcessor.ApplyDriftCorrect(ref drone, wind);
        Console.WriteLine($"По ссылке:    {drone.Velocity}");

        Console.WriteLine("\n3. Телеметрия после трёх шагов по 10 секунд");
        DroneState[] swarm = new DroneState[3];
        swarm[0] = drone;
        swarm[1] = new DroneState(102, new GeoCoordinate(56.1, 38.2), new Vector3D(0, 10, 1), 85);
        swarm[2] = new DroneState(103, new GeoCoordinate(54.7, 36.9), new Vector3D(-10, 5, 2), 60);
        for (int step = 0; step < 3; step++)
        {
            for (int i = 0; i < swarm.Length; i++)
                TelemetryProcessor.SimulateFlightStep(ref swarm[i], 10.0);
        }
        foreach (DroneState item in swarm)
            TelemetryProcessor.PrintTelemetry(in item);

        Console.WriteLine("\n4. Упаковка и распаковка");
        object boxedDrone = drone;
        // ((DroneState)boxedDrone).BatteryPercent = 50;
        // Ошибка CS0445: результат распаковки нельзя изменить напрямую.
        DroneState copy = (DroneState)boxedDrone;
        copy.BatteryPercent = 50;
        Console.WriteLine($"До перезаписи: {((DroneState)boxedDrone).BatteryPercent}%");
        boxedDrone = copy;
        Console.WriteLine($"После перезаписи: {((DroneState)boxedDrone).BatteryPercent}%");
        Console.WriteLine($"Исходный дрон: {drone.BatteryPercent}%");
    }
}
```

### Vector3D.cs

```csharp
using System;

public struct Vector3D
{
    public double X;
    public double Y;
    public double Z;

    public Vector3D(double x, double y, double z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public double Length => Math.Sqrt(X * X + Y * Y + Z * Z);

    public void Add(Vector3D other)
    {
        X += other.X;
        Y += other.Y;
        Z += other.Z;
    }

    public void Scale(double factor)
    {
        X *= factor;
        Y *= factor;
        Z *= factor;
    }

    public override string ToString() => $"[X: {X:F1}, Y: {Y:F1}, Z: {Z:F1}]";
}
```

### GeoCoordinate.cs

```csharp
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
```

### DroneState.cs

```csharp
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
```

### TelemetryProcessor.cs

```csharp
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
```

## Скриншоты работы программы

### Скриншот 1

![Скриншот 1 — Prakt-14: код и результат выполнения](01.png)
