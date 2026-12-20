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
using System.Linq;
namespace AvaloniaSerDem.ViewModels;

public partial class HistoryViewModel : ViewModelBase
{
    private readonly ISampleRepository _sampleRepository;

    public IReadOnlyList<string> Sensors { get; } = new string[] { "L", "T", "U" };

    [ObservableProperty]
    private string _selectedSensor = "L";

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]

    private string? _errorMessage;


    [ObservableProperty]
    private SensorStatistics? _selectedStats;

    //public Axis[] XAxes { get; } = new Axis[] { new DateTimeAxis(TimeSpan.FromMinutes(1), (DateTime date) => date.ToString("HH:mm:ss")) };

    public ObservableCollection<SensorStatistics> Stats { get; } = new();
        
    //CHANGED
    [ObservableProperty]
    private string _selectedSensorHIST = "";

    [ObservableProperty] private DateTime _dateFromHIST = DateTime.Today;
    [ObservableProperty] private TimeOnly _timeFromHIST = new(9, 0);

    [ObservableProperty] private DateTime _dateToHIST = DateTime.Today;
    [ObservableProperty] private TimeOnly _timeToHIST = new(9, 0);
    public ObservableCollection<string> SensorsListHIST { get; } = new();

    [ObservableProperty] private int _ammSamplesHIST = 0;
    public ObservableCollection<ISeries> SeriesHIST{ get; } = new();

    private bool _isConnectedHIST = false;

    [ObservableProperty]
    private string _statusConnectionsHIST = "Disconnected";

    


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
        var LocalStart = (DateFromHIST.Date + TimeFromHIST.ToTimeSpan()).ToUniversalTime();
        var LocalEnd = (DateToHIST.Date + TimeToHIST.ToTimeSpan()).ToUniversalTime();

        try
        {
            var samples = await _sampleRepository.GetSamplesForPeriodAsync(LocalStart, LocalEnd, SelectedSensor);
            var stats = await _sampleRepository.GetStatsForPeriodAsync(LocalStart, LocalEnd);

            Stats.Clear();

            foreach (var stat in stats)
            {
                Stats.Add(stat);
            }
            UpdateSelectedStats();
            List<DateTimePoint> timePoints = new();
            foreach (var sample in samples)
            {
                timePoints.Add(new DateTimePoint(sample.Time.ToLocalTime(), sample.Value));
            }
            LineSeries<DateTimePoint> lineSeries = new();
            lineSeries.Values = timePoints;
            lineSeries.GeometrySize = 0;
            SeriesHIST.Clear();
            SeriesHIST.Add(lineSeries);

        }
        catch (Exception ex)
        {
            ErrorMessage = $"Could not fetch data from the database: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    partial void OnSelectedSensorChanged(string value) {
        UpdateSelectedStats();
    }


    private bool CanLoad()
    {
        if (DateFromHIST < DateToHIST || (TimeFromHIST < TimeToHIST && DateFromHIST == DateToHIST))
        {
            return true;
        }
        return false;
    }

    private void UpdateSelectedStats() {
                    SelectedStats = Stats.FirstOrDefault(s => s.SensorCode == SelectedSensor);
    }
}
