namespace AvaloniaSerDem.Models;

using System;
public class TemperatureSample : Sample
{
    public TemperatureSample(int rawValue, DateTime time) : base(rawValue, time) { }

    public override string SensorName
    {
        get
        {
            return "DHT22";
        }
    }

    public override string Unit
    {
        get
        {
            return "°C";
        }
    }
    public override string Code
    {
        get
        {
            return "T";
        }
    }


    public override double Value
    {
        get
        {
            return RawValue;
        }
    }

}
