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

    [RelayCommand(CanExecute = nameof(CanConnect))]
    private async Task Connect()
    {
        if (string.IsNullOrWhiteSpace(SelectedPort))
        {
            ErrorMessage = "Select a port";
            return;
        }

        int SelectedBaudRate = 0;

        try
        {
            SelectedBaudRate = int.Parse(BaudRateInput);
        }
        catch (ArgumentNullException)
        {
            ErrorMessage = "Enter the Baud rate";
             return;
        }
        catch(FormatException) {
            ErrorMessage = "Baud rate must be a number";
              return;
        } catch(OverflowException) {
            ErrorMessage = "Too big Baud rate was provided";
            return;
        }

        if (SelectedBaudRate <= 0)
        {
            ErrorMessage = "Baud rate must be greater than zero";
            return;
        }

        try
        {
            ErrorMessage = "";

            _queue.Clear();

            _clock.Restart();
            try
            {
                StatusConnections = "Connecting...";

                var codes = await _device.ConnectAsync(SelectedPort, SelectedBaudRate);
                BuildSensors(codes);
            }
            catch (TimeoutException)
            {
                ErrorMessage = "Handshake had been rejected";
                StatusConnections = "Disconnected";
                return;
            }
            IsConnected = true;
            if (SensorsList.Count > 0)
            {
                SelectedSensor = null;
                SelectedSensor = SensorsList[0];
            }
            else {
                ErrorMessage = "Device reported no supported sensors";
            }
            _timer.Start();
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
        IsSampling = false;
        _timer.Stop();
        StatusConnections = "Disconnected";
    }
    private void OnConnectionError(Exception ex)
    {
        Dispatcher.UIThread.Post(() =>
        {
            ErrorMessage = ex.Message;
            IsConnected = false;
            IsSampling = false;
            _timer.Stop();
            StatusConnections = "Connection lost";
            Task.Run(() => _device.Disconnect());
        });
    }

    private void OnHistoryError(string str)
    {
        ErrorMessage = str;
    }
    private void BuildSensors(IReadOnlyList<string> codes) {
        foreach (var sensor in _sensors.Values)
        {
            sensor.Selected -= OnSensorSelected;
        }
        _sensors.Clear();
        Series.Clear();
        SensorsList.Clear();

        foreach(var code in codes) {
            if (!_sensorInfo.TryGetValue(code, out var info) || !_device.IsSupported(code))
            {
                ErrorMessage = $"Unknown sensor: {code}";
                continue;
            }
            var sensor = new SensorViewModel(info.Name, info.Color, code);
            sensor.Selected += OnSensorSelected;
            _sensors.Add(code, sensor);
            Series.Add(sensor.Series);
            SensorsList.Add(sensor.Name);
        }
    }

    partial void OnErrorMessageChanged(string? value)
    {
        if (!string.IsNullOrEmpty(value))
            Notifications?.Show(new Notification("Error: ", value, NotificationType.Error));
        ErrorMessage = null;
    }


}
