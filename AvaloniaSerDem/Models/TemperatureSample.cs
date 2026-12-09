namespace AvaloniaSerDem.Models;

public class TemperatureSample : Sample
{
    public TemperatureSample(int rawValue) : base(rawValue) { }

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

    public override int Value
    {
        get
        {
            return RawValue;
        }
    }

}
