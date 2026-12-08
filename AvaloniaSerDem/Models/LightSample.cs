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

}
