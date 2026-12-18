using System;
using System.Collections.Generic;
using System.Linq;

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
        return GetSample(parts[0], raw, time);
    }

    public Sample? GetSample(string code, int raw, DateTime time) {
        if (!_creators.ContainsKey(code)) return null;
        return _creators[code](raw, time);
    }

    public bool IsSupported(string code) {
        return _creators.ContainsKey(code);
    }
}
