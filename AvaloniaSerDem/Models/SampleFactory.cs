using System;
using System.Collections.Generic;

namespace AvaloniaSerDem.Models;

public class SampleFactory
{
    private readonly Dictionary<string, Func<int,DateTime, Sample>> _creators;

    public SampleFactory()
    {
        _creators = new()
        {
            ["T"] = (raw, time) => new TemperatureSample(raw, time),

            ["U"] = (raw, time) => new UltrasonicSample(raw, time),


            ["L"] = (raw, time) => new LightSample(raw, time)
        };

    }

    public Sample? Create(string line, DateTime time)
    {
        if (string.IsNullOrWhiteSpace(line)) return null;

        var parts = line.Trim().Split(";");
        if (parts.Length != 2) return null;
        if (!int.TryParse(parts[1], out int raw)) return null;

        if (!_creators.TryGetValue(parts[0], out var creator)) return null;

        return creator(raw, time);
    }

    public bool IsSupported(string code) {
        return _creators.ContainsKey(code);
    }
}
