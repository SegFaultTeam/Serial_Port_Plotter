using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using AvaloniaSerDem.Models;
using AvaloniaSerDem.Services;
using AvaloniaSerDem.ViewModels;
using AvaloniaSerDem.Views;
using Microsoft.Extensions.DependencyInjection;
namespace AvaloniaSerDem;

public partial class App : Application
{
    ServiceProvider? serviceProvider;
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        ServiceCollection serviceDescriptors = new();
        serviceDescriptors.AddSingleton<SerialConnection>();
        serviceDescriptors.AddSingleton<SampleFactory>();
        serviceDescriptors.AddSingleton<PicoDevice>();
        serviceDescriptors.AddSingleton<MainViewModel>();
        serviceDescriptors.AddSingleton<HistoryViewModel>();
        var provider = serviceDescriptors.BuildServiceProvider();
        serviceProvider = provider;
        // add 2 recorders !
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = provider.GetRequiredService<MainViewModel>()
            };

            desktop.Exit += OnExit;
        }

        base.OnFrameworkInitializationCompleted();
    }

    public void OnExit(object? sender, EventArgs e) {
        serviceProvider?.Dispose();
    }
}
