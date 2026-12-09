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
    [RelayCommand(CanExecute = nameof(CanDisconnect))]
    private async Task ToggleLed()
    {
        try
        {
            await Task.Run(() => _device.ToggleLed());
            LedOn = !LedOn;
        }
        catch (Exception err)
        {
            ErrorMessage = err.Message;
        }
    }

    [RelayCommand(CanExecute = nameof(CanDisconnect))]
    private void ToggleSampling()
    {
        if (IsSampling)
        {
            _device.StopSampling();
        }
        else
        {
            _device.StartSampling();
        }

        IsSampling = !IsSampling;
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

    partial void OnSelectedSensorChanged(string? value)
    {
        foreach (var sensor in _sensors.Values)
        {
            sensor.IsSelected = sensor.Name == value;
        }
    }
}
