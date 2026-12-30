using AumoDesktop.Shell.Routing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Serilog;

namespace AumoDesktop;

/// <summary>
/// Halaman Beranda yang ditampilkan di dalam RootFrame pada MainWindow.
/// </summary>
public sealed partial class MainPage : Page
{
    private static readonly ILogger Logger = Log.ForContext<MainPage>();

    public MainPage()
    {
        Logger.Debug("[MainPage] Ctor start");
        InitializeComponent();
        Loaded += OnLoaded;
        Logger.Debug("[MainPage] Ctor finished");
        ContentFrame.Navigate(typeof(HomePage));
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        Logger.Information("[MainPage] Loaded into visual tree (Frame={FrameName})", Frame?.Name ?? "<null>");
    }

}
