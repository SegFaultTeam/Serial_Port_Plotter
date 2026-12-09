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
}
