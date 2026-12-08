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
    [NotifyCanExecuteChangedFor(nameof(ConnectCommand))]
    [NotifyCanExecuteChangedFor(nameof(DisconnectCommand))]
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
        StatusConnections = "Disconnected";
    }


    private void OnConnectionError(Exception ex)
    {
        Dispatcher.UIThread.Post(() =>
        {
            ErrorMessage = ex.Message;
            IsConnected = false;
            StatusConnections = "Connection lost";
            Task.Run(() => _device.Disconnect());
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

    private bool CanConnect()
    {
        return !IsConnected;
    }
    private bool CanDisconnect()
    {
        return IsConnected;
    }
}
