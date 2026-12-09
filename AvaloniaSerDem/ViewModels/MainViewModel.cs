using System;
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



    private readonly PicoDevice _device = new();
    private readonly Dictionary<Type, SensorViewModel> _sensors = new();
    private readonly Stopwatch _clock = new();
    public ObservableCollection<string> AvailablePorts { get; } = new();


    [ObservableProperty]
    private string _selectedPort = "";


    [ObservableProperty]
    private string _baudRateInput = "115200";

    [ObservableProperty]
    private bool _isConnected = false;


    [ObservableProperty]
    private string _statusConnections = "Disconnected";

    [ObservableProperty]
    private string _errorMessage = "";


    public ObservableCollection<string> RecentSamples { get; } = new();


    public ObservableCollection<string> SensorsList { get; } = new();
    
    [ObservableProperty]
    private string? _selectedSensor;



    [ObservableProperty]
    private string _currentMode = "";


    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LedButtonText))]
    private bool _ledOn;

    public string LedButtonText => LedOn ? "Turn LED off" : "Turn LED on";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SamplingButtonText))]
    private bool _SamplingOn;

    public string SamplingButtonText => SamplingOn ? "Stop sampling" : "Start sampling";

    [RelayCommand]
    private void ToggleLed()
    {
        LedOn = !LedOn;
    }

   partial void OnSelectedSensorChanged(string? value)
    {
    }

    [RelayCommand]
    private void ToggleSampling()
    {
        SamplingOn = !SamplingOn;
    }



    // Plotter

    public ISeries[] Series { get; }


    // Constructor

    public MainViewModel()
    {
        _sensors[typeof(TemperatureSample)] = new SensorViewModel("Temperature", SKColors.DarkOrange, "T");
        _sensors[typeof(UltrasonicSample)] = new SensorViewModel("Ultrasonic", SKColors.Green, "U");
        _sensors[typeof(LightSample)] = new SensorViewModel("Light", SKColors.Orange, "L");
        _sensors[typeof(LightSample)].IsSelected = true;


        foreach(var sensor in _sensors.Values) {
            sensor.Selected += OnSensorSelected;
        }

        Series = _sensors.Values.Select(s => (ISeries)s.Series).ToArray();

        _device.ErrorOccurred += OnConnectionError;
        _device.SampleReceived += OnSampleReceived;
        RefreshPorts();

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

        AvailablePorts.Add("/tmp/ttyPICO");
    }

    [RelayCommand]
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


            _clock.Restart();
            try
            {
                StatusConnections = "Connecting...";
                await _device.ConnectAsync(SelectedPort, SelectedBaudRate);
            } catch(TimeoutException) {
                ErrorMessage = "Handshake had been rejected";
                StatusConnections = "";
                return;
            }
            IsConnected = true;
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
    }

    [RelayCommand]
    private void Disconnect()
    {
        _device.Disconnect();
        IsConnected = false;
        StatusConnections = "Disconnected";
    }


    private void OnSensorSelected(SensorViewModel selected)
    {
        foreach (var sensor in _sensors.Values)
        {
            if (sensor != selected)
            {
                sensor.IsSelected = false;
            }
        }
    }

    private void OnConnectionError(Exception ex)
    {
        Dispatcher.UIThread.Post(() =>
        {
            ErrorMessage = ex.Message;
            IsConnected = false;
            StatusConnections = "Connection lost";
            _device.Disconnect();
        });

    }
    private void OnSampleReceived(Sample sample)
    {
        double time = _clock.Elapsed.TotalSeconds;

        Dispatcher.UIThread.Post(() =>
        {
            if (_sensors.TryGetValue(sample.GetType(), out var sensor))
            {
                sensor.AddSample(time, sample.RawValue);
            }
            RecentSamples.Add($"{sample.SensorName}: {sample.RawValue}");
            if (RecentSamples.Count > 50)
            {
                RecentSamples.RemoveAt(0);
            }

        });
    }

}
