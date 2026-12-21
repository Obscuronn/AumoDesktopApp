using System;
using AumoDesktop.Features.Auth.Services;
using AumoDesktop.Features.Auth.Views;
using AumoDesktop.Features.Periods.Views;
using AumoDesktop.Features.Shared.Http;
using AumoDesktop.Services;
using AumoDesktop.Services.Api;
using AumoDesktop.Shell.Navigation;
using AumoDesktop.Shell.Status;
using AumoDesktop.Shell.Updates;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;

namespace AumoDesktop;

// Bagian lain dari kelas ini ada di folder Shell/Window:
//   MainWindow.Auth.cs        -> login, masuk aplikasi, keluar
//   MainWindow.Navigation.cs  -> perpindahan halaman & tab ribbon
//   MainWindow.Commands.cs    -> aksi tombol ribbon
//   MainWindow.Lifecycle.cs   -> event Loaded, Closed, & session expired
public sealed partial class MainWindow : Window
{
    private const string LogContext = "MainWindow";

    private bool _hasCheckedUpdate;
    private bool _isHandlingSessionExpired;
    private readonly UpdateCoordinator _updates;
    private readonly ApiService _api = App.Current.Services.GetRequiredService<ApiService>();
    private readonly ITokenStore _tokenStore = App.Current.Services.GetRequiredService<ITokenStore>();
    private readonly IAuthService _auth = App.Current.Services.GetRequiredService<IAuthService>();

    // Halaman Periods dibuat lewat DI (konstruktor membutuhkan ViewModel), lalu disimpan agar tidak dimuat ulang.
    private PeriodsPage? _periodsPage;
    private LoginPage? _loginPage;

    public MainWindow()
    {
        InitializeComponent();
        RibbonHost.Visibility = Visibility.Collapsed;
        MainNavigation.Visibility = Visibility.Collapsed;
        _updates = new UpdateCoordinator(SetStatus);
        GitHubUpdateService.CleanupOldExecutable();

        _tokenStore.SessionExpired += TokenStore_SessionExpired;
        Closed += MainWindow_Closed;

        // Event Loaded pada Content menjamin XamlRoot sudah siap
        if (Content is FrameworkElement rootElement)
        {
            rootElement.Loaded += RootElement_Loaded;
        }
    }

    /// <summary>Menavigasi area konten di dalam MainNavigation (RibbonNavigationView).</summary>
    internal bool NavigateWorkspace(Type pageType, object? parameter = null) =>
        MainNavigation.NavigateFrame(pageType, parameter);

    private void SetStatus(string text)
    {
        if (Content is FrameworkElement rootElement &&
            rootElement.FindName(nameof(StatusBarView)) is StatusBarView statusBarView)
        {
            statusBarView.SetStatus(text);
        }
    }
}