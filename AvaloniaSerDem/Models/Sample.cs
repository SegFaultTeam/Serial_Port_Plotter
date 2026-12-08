using System;

namespace AvaloniaSerDem.Models;

public abstract class Sample
{
    public int RawValue { get; }

    public abstract string SensorName { get; }

    protected Sample(int rawValue)
    {
        this.RawValue = rawValue;
    }

}
