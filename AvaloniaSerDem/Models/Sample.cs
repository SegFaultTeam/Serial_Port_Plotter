using System;

namespace AvaloniaSerDem.Models;

public abstract class Sample
{
    public int RawValue { get; }
    public DateTime Time{ get; }
    public abstract string SensorName { get; }

    public abstract double Value { get; }
    public abstract string Unit { get; }
    public abstract string Code { get; }

    protected Sample(int rawValue, DateTime time)
    {
        this.RawValue = rawValue;
        this.Time = time;
    }


}
