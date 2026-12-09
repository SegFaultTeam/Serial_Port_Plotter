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

    public override string Unit
    {
        get
        {
            return "Cm";
        }
    }
    public override string Code
    {
        get
        {
            return "U";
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
