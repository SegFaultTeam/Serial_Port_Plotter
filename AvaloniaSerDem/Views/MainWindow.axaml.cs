using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using AvaloniaSerDem.ViewModels;

namespace AvaloniaSerDem.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        var notifications = new WindowNotificationManager(this)
        {
            Position = NotificationPosition.TopCenter,
            MaxItems = 3
        };

        DataContextChanged += (_, _) =>
        {
            if (DataContext is MainViewModel vm)
                vm.Notifications = notifications;
        };

    }
}