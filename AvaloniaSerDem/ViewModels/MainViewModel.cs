using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaSerDem.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableCollection]
    private List<string> serialPortConnection_;

    [ObservableProperty]
    private string baudrateInput_;

    [ObservableCollection]
    private List<string> sensors_;

    [ObservableProperty]
    private string statusConnections_;

    [ObservableProperty]
    private string errorMessage_;

    [ObservableProperty]
    private string errorMessage_;

    [ObservableProperty]
    private string currentMode_;

    [ObservableProperty]

    private bool connectionBeingProcessed_;

    [ObservableProperty]
    private bool ledOn_;


}
