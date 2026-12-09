using System;
using System.Collections.Generic;
using AvaloniaSerDem.Models;

namespace AvaloniaSerDem.Services;

public class SampleFactory
{
    private readonly Dictionary<string, Func<int, Sample>> _creators;

    public SampleFactory()
    {
        _creators = new()
        {
            ["T"] = raw => new TemperatureSample(raw),

            ["U"] = raw => new UltrasonicSample(raw),


            ["L"] = raw => new LightSample(raw)
        };

    }

    public Sample? Create(string line)
    {
        Console.WriteLine(line);
        if (string.IsNullOrWhiteSpace(line)) return null;

        var parts = line.Trim().Split(";");
        if (parts.Length != 2) return null;
        if (!int.TryParse(parts[1], out int raw)) return null;

        if (!_creators.TryGetValue(parts[0], out var creator)) return null;

        return creator(raw);
    }

    public bool IsSupported(string code) {
        return _creators.ContainsKey(code);
    }
}
