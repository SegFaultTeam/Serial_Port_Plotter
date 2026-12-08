using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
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

    private readonly SerialConnection _serialConnection = new();
    private readonly SampleFactory _sampleFactory = new();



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


    [ObservableProperty]
    private string _currentMode = "";


    [ObservableProperty]
    private bool _ledOn;

    // Plotter

    public ISeries[] Series { get; }


    // Constructor

    public MainViewModel()
    {
        _sensors[typeof(TemperatureSample)] = new SensorViewModel("Temperature", SKColors.DarkOrange);
        _sensors[typeof(UltrasonicSample)] = new SensorViewModel("Ultrasonic", SKColors.Green);
        _sensors[typeof(LightSample)] = new SensorViewModel("Light", SKColors.Orange);
        _serialConnection.ErrorOccurred += OnConnectionError;
        _serialConnection.LineReceived += OnLineReceived;
        Series = _sensors.Values.Select(s => (ISeries)s.Series).ToArray();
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
    }

    [RelayCommand]
    private void Connect()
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

        if(SelectedBaudRate <= 0) {
            ErrorMessage = "Baud rate must be greater than zero";
            return;
        }

        try
        {
                       _clock.Restart();
            _serialConnection.Open(SelectedPort, SelectedBaudRate);
            IsConnected = true;
            ErrorMessage = "";
            StatusConnections = "Connected";


        }
        catch (UnauthorizedAccessException)
        {
            ErrorMessage = "Port is not accessible.";
        }
        catch (IOException ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    [RelayCommand]
    private void Disconnect()
    {
        _serialConnection.Close();
        IsConnected = false;
        StatusConnections = "Disconnected";
    }


    private void OnConnectionError(Exception ex)
    {
        Dispatcher.UIThread.Post(() =>
        {
            ErrorMessage = ex.Message;
            IsConnected = false;
            StatusConnections = "Connection lost";
            _serialConnection.Close();
        });

    }
    private void OnLineReceived(string line)
    {
        var sample = _sampleFactory.Create(line);
        if (sample == null) return;
        double time = _clock.Elapsed.TotalSeconds;

        Dispatcher.UIThread.Post(() =>
        {
            if(_sensors.TryGetValue(sample.GetType(), out var sensor)) {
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
