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


    private const int TIMER_INTERVAL_MS = 50;
    private const int MAX_SAMPLES_PER_SEC = 200;
    private readonly PicoDevice _device = new();
    private readonly Dictionary<Type, SensorViewModel> _sensors = new();
    private readonly Stopwatch _clock = new();
    public ObservableCollection<string> AvailablePorts { get; } = new();
    private readonly ConcurrentQueue<(double Time, Sample Sample)> _queue = new();
    private readonly DispatcherTimer _timer;
    [ObservableProperty]
    private string _selectedPort = "";


    [ObservableProperty]
    private string _baudRateInput = "115200";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ConnectCommand))]
    [NotifyCanExecuteChangedFor(nameof(DisconnectCommand))]
    [NotifyCanExecuteChangedFor(nameof(ToggleSamplingCommand))]
    [NotifyCanExecuteChangedFor(nameof(ToggleLedCommand))]
    private bool _isConnected = false;


    [ObservableProperty]
    private string _statusConnections = "Disconnected";

    [ObservableProperty]
    private string _errorMessage = "";

    public ObservableCollection<string> RecentSamples { get; } = new();


    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LedButtonText))]
    private bool _ledOn;


    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SamplingButtonText))]
    private bool _isSampling;

    public string LedButtonText => LedOn ? "LED off" : "LED on";
    public string SamplingButtonText => IsSampling ? "Stop sampling" : "Start sampling";
    public IEnumerable<string> SensorsList => _sensors.Values.Select(s => s.Name);

    [ObservableProperty]
    private string? _selectedSensor;

    public IEnumerable<SensorViewModel> Sensors => _sensors.Values;
    // Plotter

    public ISeries[] Series { get; }


    // Constructor

    public MainViewModel()
    {
        _sensors[typeof(TemperatureSample)] = new SensorViewModel("Temperature", SKColors.DarkOrange, "T");
        _sensors[typeof(UltrasonicSample)] = new SensorViewModel("Ultrasonic", SKColors.Green, "U");
        _sensors[typeof(LightSample)] = new SensorViewModel("Light", SKColors.Orange, "L");
        _sensors[typeof(LightSample)].IsSelected = true;
        SelectedSensor = "Light";

        foreach (var sensor in _sensors.Values)
        {
            sensor.Selected += OnSensorSelected;
        }

        Series = _sensors.Values.Select(s => (ISeries)s.Series).ToArray();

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
