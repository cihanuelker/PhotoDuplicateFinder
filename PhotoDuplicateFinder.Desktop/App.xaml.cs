using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PhotoDuplicateFinder.Core.Interfaces;
using PhotoDuplicateFinder.Core.Services;
using PhotoDuplicateFinder.Desktop.ViewModels;
using System.Windows;

namespace PhotoDuplicateFinder.Desktop;

public partial class App : Application
{
    public IHost AppHost { get; }

    public new static App Current => (App)Application.Current;

    public App()
    {
        AppHost = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                // Core Services
                services.AddSingleton<IFileScanner, FileScanner>();
                services.AddSingleton<IImageHasher, ImageHasher>();
                services.AddSingleton<IDuplicateFinder, DuplicateFinder>();

                // ViewModels
                services.AddTransient<MainViewModel>();
            })
            .Build();
    }

    protected override async void OnStartup(StartupEventArgs e)
    {
        await AppHost.StartAsync();

        var mainWindow = new MainWindow
        {
            DataContext = AppHost.Services.GetRequiredService<MainViewModel>()
        };
        mainWindow.Show();

        base.OnStartup(e);
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        await AppHost.StopAsync();
        AppHost.Dispose();
        base.OnExit(e);
    }
}

