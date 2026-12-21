using System;
using AumoDesktop.Features.Auth.Services;
using AumoDesktop.Features.Auth.Views;
using AumoDesktop.Features.Periods.Views;
using AumoDesktop.Features.Shared.Http;
using AumoDesktop.Services;
using AumoDesktop.Services.Api;
using AumoDesktop.Shell.Navigation;
using AumoDesktop.Shell.Status;
using StatusBarView = AumoDesktop.Shell.Status.StatusBarView;
using AumoDesktop.Shell.Updates;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Serilog;

namespace AumoDesktop;

// Bagian lain dari kelas ini ada di folder Shell/Window:
//   MainWindow.Auth.cs        -> login, masuk aplikasi, keluar
//   MainWindow.Navigation.cs  -> perpindahan halaman & tab ribbon
//   MainWindow.Commands.cs    -> aksi tombol ribbon
//   MainWindow.Lifecycle.cs   -> event Loaded, Closed, & session expired
public sealed partial class MainWindow : Window
{
    private const string LogContext = "MainWindow";
    private static readonly ILogger Log = Serilog.Log.ForContext<MainWindow>();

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
        Log.Information("[{LogContext}] Initializing MainWindow", LogContext);

        InitializeComponent();
        RibbonHost.Visibility = Visibility.Collapsed;
        MainNavigation.Visibility = Visibility.Collapsed;

        Log.Debug(
            "[{LogContext}] Initial visibility set: RibbonHost={RibbonVisibility}, MainNavigation={NavVisibility}",
            LogContext,
            RibbonHost.Visibility,
            MainNavigation.Visibility);

        _updates = new UpdateCoordinator(SetStatus);
        GitHubUpdateService.CleanupOldExecutable();

        _tokenStore.SessionExpired += TokenStore_SessionExpired;
        Closed += MainWindow_Closed;

        // Event Loaded pada Content menjamin XamlRoot sudah siap
        if (Content is FrameworkElement rootElement)
        {
            rootElement.Loaded += RootElement_Loaded;
            Log.Debug("[{LogContext}] Subscribed to Content.Loaded ({RootType})", LogContext, rootElement.GetType().Name);
        }
        else
        {
            Log.Warning("[{LogContext}] MainWindow.Content is null or not FrameworkElement; Loaded hook skipped", LogContext);
        }
    }

    /// <summary>Menavigasi area konten di dalam MainNavigation (RibbonNavigationView).</summary>
    internal bool NavigateWorkspace(Type pageType, object? parameter = null)
    {
        var navVisibility = MainNavigation.Visibility;
        var ribbonVisibility = RibbonHost.Visibility;

        try
        {
            var navigated = MainNavigation.NavigateFrame(pageType, parameter);

            if (!navigated)
            {
                Log.Warning(
                    "[{LogContext}] NavigateWorkspace returned false for {PageType} (MainNavigation={NavVisibility}, RibbonHost={RibbonVisibility})",
                    LogContext,
                    pageType.FullName,
                    navVisibility,
                    ribbonVisibility);
            }
            else
            {
                Log.Information(
                    "[{LogContext}] NavigateWorkspace succeeded for {PageType} (MainNavigation={NavVisibility}, RibbonHost={RibbonVisibility})",
                    LogContext,
                    pageType.FullName,
                    navVisibility,
                    ribbonVisibility);
            }

            return navigated;
        }
        catch (Exception ex)
        {
            Log.Error(
                ex,
                "[{LogContext}] NavigateWorkspace threw for {PageType} (MainNavigation={NavVisibility}, RibbonHost={RibbonVisibility})",
                LogContext,
                pageType.FullName,
                navVisibility,
                ribbonVisibility);
            throw;
        }
    }

    private void SetStatus(string text)
    {
        if (Content is FrameworkElement rootElement &&
            rootElement.FindName(nameof(StatusBarView)) is StatusBarView statusBarView)
        {
            statusBarView.SetStatus(text);
        }
        else
        {
            Log.Debug("[{LogContext}] StatusBarView not found when setting status: {StatusText}", LogContext, text);
        }
    }
}