using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace AvaloniaSerDem.ViewModels;

public partial class SensorViewModel : ObservableObject
{
    private const int MaxPoints = 8000;
    public string Name { get; }
    public ObservableCollection<ObservablePoint> Points { get; }
    public LineSeries<ObservablePoint> Series { get; }
    public string Code { get; }
    public event Action<SensorViewModel>? Selected;
    [ObservableProperty]
    private bool _isSelected = false;

    public SensorViewModel(string name, SKColor color, string code)
    {
        this.Name = name;
        this.Points = new();
        this.Code = code;
        this.Series = new()
        {
            Values = Points,
            Name = name,

            GeometrySize = 0,
            Fill = null,
            IsVisible = IsSelected,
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

    partial void OnIsSelectedChanged(bool value)
    {
        Series.IsVisible = value;
        if (value)
        {
            Selected?.Invoke(this);
        }
    }
}
