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

    public ObservableCollection<string> Sensors { get;} = new();

    [ObservableProperty]
    private string _selectedSensor = "";

    [ObservableProperty]
    private bool _isLoading;

     public event Action<string>? ErrorOccurred;


    [ObservableProperty]
    private SensorStatistics? _selectedStats;

    public Axis[] XAxes { get; } = new Axis[] { new DateTimeAxis(TimeSpan.FromMinutes(1), (DateTime date) => date.ToString("HH:mm:ss")) };

    public ObservableCollection<SensorStatistics> Stats { get; } = new();

    [NotifyCanExecuteChangedFor(nameof(LoadCommand))]
    [ObservableProperty] private DateTime _dateFromHIST = DateTime.Today;
    [NotifyCanExecuteChangedFor(nameof(LoadCommand))]
    [ObservableProperty] private TimeOnly _timeFromHIST = new(9, 0);

    [NotifyCanExecuteChangedFor(nameof(LoadCommand))]
    [ObservableProperty] private DateTime _dateToHIST = DateTime.Today;

    [NotifyCanExecuteChangedFor(nameof(LoadCommand))]
    [ObservableProperty] private TimeOnly _timeToHIST = new(10, 0);

    public ObservableCollection<ISeries> SeriesHIST{ get; } = new();


    


    public HistoryViewModel(ISampleRepository sampleRepository)
    {
        ArgumentNullException.ThrowIfNull(sampleRepository);
        _sampleRepository = sampleRepository;
    }

    public async Task LoadSensorsAsync()
    {
        try
        {
            var sensorslist = await _sampleRepository.GetSensorsListAsync();
            Sensors.Clear();
            foreach(var Sv in sensorslist){
                Sensors.Add(Sv);
            }
            if(Sensors.Count != 0)
            {
                SelectedSensor = Sensors[0];
            }   
        }
        catch(Exception ex)
        {
            ErrorOccurred?.Invoke($"Could not fetch SensorsList from the database: {ex.Message}");   
        }
    }

    [RelayCommand(CanExecute = nameof(CanLoad))]
    private async Task LoadAsync()
    {
        IsLoading = true;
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
            ErrorOccurred?.Invoke($"Could not fetch data from the database: {ex.Message}");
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
                    SelectedStats = Stats.FirstOrDefault(s => s.SensorName == SelectedSensor);
    }
}
