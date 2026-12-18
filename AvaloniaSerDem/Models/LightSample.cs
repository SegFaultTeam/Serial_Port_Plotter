using System;

namespace AvaloniaSerDem.Models;

public class LightSample : Sample
{
    public LightSample(int rawValue, DateTime time) : base(rawValue, time) { }

    public override string SensorName
    {
        get
        {
            return "LDR";
        }
    }
    public override string Code
    {
        get
        {
            return "L";
        }
    }


    public override string Unit
    {
        get
        {
            return "%";
        }
    }

    public override double Value
    {
        get
        {
            return RawValue / 4095.0 * 100;
        }
    }

}
