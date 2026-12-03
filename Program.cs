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
