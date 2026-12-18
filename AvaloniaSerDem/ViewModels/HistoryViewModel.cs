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

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoadCommand))]
    private DateTime? _dateStart = DateTime.Today;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoadCommand))]
    private DateTime? _dateEnd = DateTime.Today;



    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoadCommand))]
    private TimeSpan? _timeStart = DateTime.Now.TimeOfDay - TimeSpan.FromHours(1);

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoadCommand))]
    private TimeSpan? _timeEnd = DateTime.Now.TimeOfDay;

    public DateTime Start  => DateStart.Value.Date + TimeStart.Value;
    public DateTime End => DateEnd.Value.Date + TimeEnd.Value;


    public IReadOnlyList<string> Sensors { get; } = new string[] { "L", "T", "U" };
    [ObservableProperty]

    private string _selectedSensor = "L";

    [ObservableProperty]

    private bool _isLoading;

    [ObservableProperty]

    private string? _errorMessage;


    [ObservableProperty]
    private SensorStatistics? _selectedStats;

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
            Series.Clear();
            Series.Add(lineSeries);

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
        if (DateStart.HasValue && DateEnd.HasValue && TimeStart.HasValue && TimeEnd.HasValue)
        {
            return Start < End;
        }
        return false;
    }

    private void UpdateSelectedStats() {
                    SelectedStats = Stats.FirstOrDefault(s => s.SensorCode == SelectedSensor);
    }
}
