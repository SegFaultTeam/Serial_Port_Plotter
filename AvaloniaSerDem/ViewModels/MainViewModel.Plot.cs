using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Threading;
using AvaloniaSerDem.Models;
using AvaloniaSerDem.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LiveChartsCore;
using SkiaSharp;

namespace AvaloniaSerDem.ViewModels;

public partial class MainViewModel : ViewModelBase
{

    private void OnSampleReceived(Sample sample)
    {
        double time = _clock.Elapsed.TotalSeconds;

        _queue.Enqueue((time, sample));
    }


    private void OnTick(object? sender, EventArgs e)
    {
        int count = 0;
        item? tempItem = null;
        while (count < MAX_SAMPLES_PER_SEC && _queue.TryDequeue(out var item))
        {
            _sensors.TryGetValue(item.Sample.GetType(), out var sensor);
            if (sensor != null)
            {
                sensor.AddSample(item.Time, item.Sample.RawValue);
            }

            tempItem = item;
            count++;
        }

        if(tempItem != null) {
             RecentSamples.Add($"{tempItem.Sample.SensorName}: {tempItem.Sample.Value:F1} {itempItemt.Sample.Unit}");
        }
        while (RecentSamples.Count > 50)
        {
            RecentSamples.RemoveAt(0);
        }
    }
}
