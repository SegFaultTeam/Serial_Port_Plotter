namespace AvaloniaSerDem.Models;

public class UltrasonicSample : Sample
{
    public UltrasonicSample(int rawValue) : base(rawValue) { }

    public override string SensorName
    {
        get
        {
            return "HCSR04";
        }
    }

}
