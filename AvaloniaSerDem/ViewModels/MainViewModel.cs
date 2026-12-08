using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaSerDem.ViewModels;

public partial class MainViewModel : ViewModelBase
{

    public ObservableCollection<string> AvailablePorts { get; } = new();

    [ObservableProperty]
    private string _selectedPort = "";


    [ObservableProperty]
    private string _baudrateInput = "";

    public ObservableCollection<string> Sensors { get; } = new();

    [ObservableProperty]
    private string _statusConnections = "";

    [ObservableProperty]
    private string _errorMessage = "";


    [ObservableProperty]
    private string _currentMode = "";

    [ObservableProperty]

    private bool _connectionBeingProcessed;

    [ObservableProperty]
    private bool _ledOn;


}
