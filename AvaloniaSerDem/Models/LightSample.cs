namespace AvaloniaSerDem.Models;

public class LightSample : Sample
{
    public LightSample(int rawValue) : base(rawValue) { }

    public override string SensorName
    {
        get
        {
            return "LDR";
        }
    }

    public override string Unit
    {
        get
        {
            return "%";
        }
    }

    public override int Value
    {
        get
        {
            return RawValue / 4095.0 * 100;
        }
    }

}
