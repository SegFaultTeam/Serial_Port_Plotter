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
    private readonly ConcurrentQueue<(double Time, Sample Sample)> _queue = new ();
    private readonly DispatcherTimer _timer;
    [ObservableProperty]
    private string _selectedPort = "";


    [ObservableProperty]
    private string _baudRateInput = "115200";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ConnectCommand))]
    [NotifyCanExecuteChangedFor(nameof(DisconnectCommand))]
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
        _sensors[typeof(UltrasonicSample)].IsSelected = true;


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

    [RelayCommand]

    private void RefreshPorts()
    {
        AvailablePorts.Clear();
        var ports = SerialPortScanner.GetAvailablePorts();

        foreach (var port in ports)
        {
            AvailablePorts.Add(port);
        }
    }

    [RelayCommand(CanExecute = nameof(CanConnect))]
    private async Task Connect()
    {
        if (string.IsNullOrWhiteSpace(SelectedPort))
        {
            ErrorMessage = "Select a port";
            return;
        }

        if (!int.TryParse(BaudRateInput, out int SelectedBaudRate))
        {
            ErrorMessage = "Baud rate must be a number";
            return;
        }

        if (SelectedBaudRate <= 0)
        {
            ErrorMessage = "Baud rate must be greater than zero";
            return;
        }

        try
        {
            foreach (var sensor in _sensors)
            {
                sensor.Value.Points.Clear();
            }

            _queue.Clear();

            _clock.Restart();
            try
            {
                StatusConnections = "Connecting...";
               var chosen = _sensors.Values.First(s => s.IsSelected == true);
                await _device.ConnectAsync(SelectedPort, SelectedBaudRate, chosen.Code);
            }
            catch (TimeoutException)
            {
                ErrorMessage = "Handshake had been rejected";
                StatusConnections = "Disconnected";
                return;
            }
            IsConnected = true;
            _timer.Start();
            ErrorMessage = "";
            StatusConnections = "Connected";


        }
        catch (UnauthorizedAccessException)
        {
            ErrorMessage = "Port is not accessible.";
            StatusConnections = "Disconnected";
        }
        catch (IOException ex)
        {
            ErrorMessage = ex.Message;
            StatusConnections = "Disconnected";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            StatusConnections = "Disconnected";
        }
    }

    [RelayCommand(CanExecute = nameof(CanDisconnect))]
    private async Task Disconnect()
    {
        StatusConnections = "Disconnecting...";
        await Task.Run(() => _device.Disconnect());
        IsConnected = false;
        _timer.Stop();
        StatusConnections = "Disconnected";
    }

    [RelayCommand]

    private async Task ToggleLed()
    {

    }

    [RelayCommand]

    private async Task ToggleSampling() {

    }

    private void OnConnectionError(Exception ex)
    {
        Dispatcher.UIThread.Post(() =>
        {
            ErrorMessage = ex.Message;
            IsConnected = false;
            _timer.Stop();
            StatusConnections = "Connection lost";
            Task.Run(() => _device.Disconnect());
        });

    }
    private void OnSampleReceived(Sample sample)
    {
        double time = _clock.Elapsed.TotalSeconds;

        _queue.Enqueue((time, sample));
    }
    private async void OnSensorSelected(SensorViewModel sensor)
    {
        if (!IsConnected) return;


        try
        {
            await _device.ChangeSensor(sensor.Code);
        }
        catch (IOException ex)
        {
            ErrorMessage = ex.Message;
        }
        catch (InvalidOperationException ex)
        {
            ErrorMessage = ex.Message;
        }
        catch (TimeoutException ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    private void OnTick(object? sender, EventArgs e)
    {
        int count = 0;
        while (count < MAX_SAMPLES_PER_SEC && _queue.TryDequeue(out var item))
        {
            _sensors.TryGetValue(item.Sample.GetType(), out var sensor);
            if (sensor != null)
            {
                sensor.AddSample(item.Time, item.Sample.RawValue);
            }
            RecentSamples.Add($"{item.Sample.SensorName}: {item.Sample.RawValue}");
            count++;
        }
        while (RecentSamples.Count > 50)
        {
            RecentSamples.RemoveAt(0);
        }
    }


    partial void OnSelectedSensorChanged(string? value) {
        foreach (var sensor in _sensors.Values)
        {
            sensor.IsSelected = sensor.Name == value;
        }
    }

    private bool CanConnect()
    {
        return !IsConnected;
    }
    private bool CanDisconnect()
    {
        return IsConnected;
    }
}
