using System;
using System.Threading.Tasks;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaSerDem.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] private string _databaseStatus = "Disconnected";
    [ObservableProperty] private int _savedSamples = 0; 

    private void OnDBError(Exception ex)
    {
        Dispatcher.UIThread.Post(() =>
        {
            ErrorMessage = ex.Message;
            DatabaseStatus = "Error";
        });
    }

    private void OnDBSuccsess()
    {
        Dispatcher.UIThread.Post(() =>
        {
           DatabaseStatus = "Connected";
           _ = History.LoadSensorsAsync();
        });
    }
}
