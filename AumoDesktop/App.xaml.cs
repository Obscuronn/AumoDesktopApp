using System;
using AumoDesktop.Extensions;
using AumoDesktop.Features.Home.Views;
using AumoDesktop.Services;
using AumoDesktop.Services.Api;
using AumoDesktop.Shell.Navigation;
using AumoDesktop.Shell.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AumoDesktop;

public partial class App : Application
{
    private const string ThemeSettingKey = "AppRequestedTheme";
    private Window? _window;

    public IServiceProvider Services { get; }
    public new static App Current => (App)Application.Current;
    public static Frame? RootFrame { get; private set; }

    public App()
    {
        AppSentry.Init();
        AppLogger.Init();
        RegisterGlobalExceptionHandlers();

        InitializeComponent();
        Services = new ServiceCollection()
            .AddAumoServices()
            .BuildServiceProvider();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        var mainWindow = new MainWindow();
        _window = mainWindow;


        SetTheme(GetSavedTheme());
        RootFrame = mainWindow.Content as Frame;
        RootFrame?.Navigate(typeof(HomePage));

        mainWindow.Activate();

        // Bangunkan server sejak aplikasi dibuka (cold start), tanpa menunggu hasilnya
        _ = Services.GetRequiredService<ApiService>().CheckServerHealthAsync("/health");
    }
}