using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using AvaloniaSerDem.Models;
using AvaloniaSerDem.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using LiveChartsCore;
using CommunityToolkit.Mvvm.Input;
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
        var LocalStart = Start.ToUniversalTime();
        var LocalEnd = End.ToUniversalTime();

        try {
            var samples = await _sampleRepository.GetSamplesForPeriodAsync(LocalStart, LocalEnd, SelectedSensor);
            var stats = await _sampleRepository.GetStatsForPeriodAsync(LocalStart, LocalEnd);

            Stats.Clear();

            foreach(var stat in stats) {
                Stats.Add(stat);
            }
        } catch(Exception) {

        } finally {
            IsLoading = false;
        }
    }

    private bool CanLoad()
    {
        return Start < End;
    }
}
