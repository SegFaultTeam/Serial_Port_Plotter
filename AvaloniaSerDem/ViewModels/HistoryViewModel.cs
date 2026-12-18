using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using AvaloniaSerDem.Models;
using AvaloniaSerDem.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using LiveChartsCore;
using CommunityToolkit.Mvvm.Input;
using LiveChartsCore.Kernel;
using System.Collections.Generic;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;
namespace AvaloniaSerDem.ViewModels;

public partial class HistoryViewModel : ViewModelBase
{
    private readonly ISampleRepository _sampleRepository;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoadCommand))]
    private DateTime _start = DateTime.Now.AddHours(-1);

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoadCommand))]
    private DateTime _end = DateTime.Now;

    [ObservableProperty]

    private string _selectedSensor = "L";

    [ObservableProperty]

    private bool _isLoading;

    [ObservableProperty]

    private string? _errorMessage;

    public Axis[] XAxes { get; } = new Axis[] { new DateTimeAxis(TimeSpan.FromMinutes(1), (DateTime date) => date.ToString("HH:mm:ss")) };

    public ObservableCollection<SensorStatistics> Stats { get; } = new();
   public ObservableCollection<ISeries> Series{ get; } = new();




    public HistoryViewModel(ISampleRepository sampleRepository)
    {
        ArgumentNullException.ThrowIfNull(sampleRepository);
        _sampleRepository = sampleRepository;
    }

    [RelayCommand(CanExecute = nameof(CanLoad))]
    private async Task LoadAsync()
    {
        IsLoading = true;
        ErrorMessage = null;
        var LocalStart = Start.ToUniversalTime();
        var LocalEnd = End.ToUniversalTime();

        try {
            var samples = await _sampleRepository.GetSamplesForPeriodAsync(LocalStart, LocalEnd, SelectedSensor);
            var stats = await _sampleRepository.GetStatsForPeriodAsync(LocalStart, LocalEnd);

            Stats.Clear();

            foreach (var stat in stats)
            {
                Stats.Add(stat);
            }
            List<DateTimePoint> timePoints = new();
            foreach (var sample in samples)
            {
                timePoints.Add(new DateTimePoint(sample.Time.ToLocalTime(), sample.Value));
            }

            LineSeries<DateTimePoint> lineSeries = new();
            lineSeries.Values = timePoints;
            lineSeries.GeometrySize = 0;
            Series.Clear();
            Series.Add(lineSeries);

        } catch(Exception ex) {
            ErrorMessage = $"Could not fetch data from the database: {ex.Message}";
        } finally {
            IsLoading = false;
        }
    }

    private bool CanLoad()
    {
        return Start < End;
    }
}
