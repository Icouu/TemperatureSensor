using System;

public class TemperatureSensor
{
    public string Room { get; }
    public double Temperature { get; private set; }

    public TemperatureSensor(string room, double temperature)
    {
        Room = room;
        Temperature = temperature;
    }

    public bool SetTemperature(double value)
    {
        if (value >= -30 && value <= 60)
        {
            Temperature = value;
            return true;
        }

        return false;
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        TemperatureSensor sensor1 = new TemperatureSensor("Кухня", 20);
        TemperatureSensor sensor2 = new TemperatureSensor("Спалня", 18);

        Console.WriteLine(sensor1.SetTemperature(22.5)); 
        Console.WriteLine(sensor2.SetTemperature(100)); 

        PrintSensor(sensor1);
        PrintSensor(sensor2);
    }

    public static void PrintSensor(TemperatureSensor sensor)
    {
        Console.WriteLine($"{sensor.Room}: {sensor.Temperature} °C");
    }
}