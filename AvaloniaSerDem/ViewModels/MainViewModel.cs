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
using Avalonia.Controls.Notifications;

namespace AvaloniaSerDem.ViewModels;

public partial class MainViewModel : ViewModelBase
{


    private const int TIMER_INTERVAL_MS = 50;
    private const int MAX_SAMPLES_PER_SEC = 1000;
    private const int RECENT_SAMPLES_MAX = 30;

    private readonly ConcurrentQueue<(double Time, Sample Sample)> _queue = new();
    private readonly DispatcherTimer _timer;
    private readonly PicoDevice _device = new();
    private readonly Dictionary<string, SensorViewModel> _sensors = new();
    private readonly Stopwatch _clock = new();

    public ObservableCollection<string> AvailablePorts { get; } = new();
    [ObservableProperty]
    private string _selectedPort = "";


    //CHANGED
    [ObservableProperty]
    private string _selectedSensorSQL = "";

    [ObservableProperty] private DateTime _dateFromSql = DateTime.Today;
    [ObservableProperty] private TimeOnly _timeFromSql = new(9, 0);

    [ObservableProperty] private DateTime _dateToSql = DateTime.Today;
    [ObservableProperty] private TimeOnly _timeToSql = new(9, 0);
    public ObservableCollection<string> SensorsListSQL { get; } = new();

    [ObservableProperty] private string _countSamplesSql = "NOT FOUND";
    [ObservableProperty] private string _minSensorSQL = "NOT FOUND";
    [ObservableProperty] private string _maxSensorSQL = "NOT FOUND";
    [ObservableProperty] private string _avgSensorSQL = "NOT FOUND";

    [ObservableProperty] private int _ammSamplesSql = 0;
    public ObservableCollection<ISeries> SeriesSQL{ get; } = new();

    private bool _isConnectedSQL = false;

    [ObservableProperty]
    private string _statusConnectionsSQL = "Disconnected";

    [RelayCommand]
    void load()
    {
        //do staff
    }

    
    //CHANGED


    [ObservableProperty]
    private string _baudRateInput = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ConnectCommand))]
    [NotifyCanExecuteChangedFor(nameof(DisconnectCommand))]
    [NotifyCanExecuteChangedFor(nameof(ToggleSamplingCommand))]
    [NotifyCanExecuteChangedFor(nameof(ToggleLedCommand))]
    private bool _isConnected = false;


    [ObservableProperty]
    private string _statusConnections = "Disconnected";

    [ObservableProperty]
    private string? _errorMessage = "";
    public INotificationManager? Notifications { get; set; }

    public ObservableCollection<string> RecentSamples { get; } = new();


    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LedButtonText))]
    private bool _ledOn;


    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SamplingButtonText))]
    private bool _isSampling;

    public string LedButtonText => LedOn ? "LED off" : "LED on";
    public string SamplingButtonText => IsSampling ? "Stop sampling" : "Start sampling";
    public ObservableCollection<string> SensorsList { get; } = new();

    [ObservableProperty]
    private string? _selectedSensor;

    public IEnumerable<SensorViewModel> Sensors => _sensors.Values;

    public ObservableCollection<ISeries> Series{ get; } = new();
    private readonly Dictionary<string, (string Name, SKColor Color)> _sensorInfo = new()
    {
        ["T"] = ("Temperature", SKColors.OrangeRed),
        ["L"] = ("Light", SKColors.Gold),
        ["U"] = ("Ultrasonic", SKColors.DeepSkyBlue),
    };
    // Constructor

    public MainViewModel()
    {

        _device.ErrorOccurred += OnConnectionError;
        _device.SampleReceived += OnSampleReceived;
        RefreshPorts();
        _timer = new();
        _timer.Interval = TimeSpan.FromMilliseconds(TIMER_INTERVAL_MS);
        _timer.Tick += OnTick;

    }


    // Commands

    private bool CanConnect()
    {
        return !IsConnected;
    }
    private bool CanDisconnect()
    {
        return IsConnected;
    }
}
