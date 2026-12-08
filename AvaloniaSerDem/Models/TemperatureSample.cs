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

}
