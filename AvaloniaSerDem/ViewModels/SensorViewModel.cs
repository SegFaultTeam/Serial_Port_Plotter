using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace AvaloniaSerDem.ViewModels;

public class SensorViewModel : ObservableObject
{
    private const int MaxPoints = 130;
    public string Name { get; }
    public ObservableCollection<ObservablePoint> Points { get; }
    public LineSeries<ObservablePoint> Series { get; }

    public SensorViewModel(string name, SKColor color)
    {
        this.Name = name;
        this.Points = new();

        this.Series = new()
        {
            Values = Points,
            Name = name,

            GeometrySize = 0,
            Fill = null,

            LineSmoothness = 0,
            Stroke = new SolidColorPaint(color)
            {
                StrokeThickness = 2
            }
        };

    }

    public void AddSample(double time, double value)
    {
        Points.Add(new ObservablePoint(time, value));

        if (Points.Count > MaxPoints)
        {
            Points.RemoveAt(0);
        }
    }
}
