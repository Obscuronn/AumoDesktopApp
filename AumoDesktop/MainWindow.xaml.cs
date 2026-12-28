using System;
using AumoDesktop.Features.Auth.Services;
using AumoDesktop.Features.Auth.Views;
using AumoDesktop.Features.Periods.Views;
using AumoDesktop.Features.Shared.Http;
using AumoDesktop.Services;
using AumoDesktop.Services.Api;
using AumoDesktop.Services.Github;
using AumoDesktop.Services.Update;
using AumoDesktop.Shell.Navigation;
using AumoDesktop.Shell.Ribbon;
using AumoDesktop.Shell.Routing;
using AumoDesktop.Shell.Status;
using AumoDesktop.Shell.Updates;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Serilog;

namespace AumoDesktop;

public sealed partial class MainWindow : Window
{
    private const string LogContext = "MainWindow";
    private static readonly ILogger Log = Serilog.Log.ForContext<MainWindow>();

    private bool _hasCheckedUpdate;
    private bool _isHandlingSessionExpired;
    private readonly EventHandler<object> _ribbonTabChangedHandler;
    private readonly UpdateCoordinator _updates;
    private readonly ApiService _api = App.Current.Services.GetRequiredService<ApiService>();
    private readonly ITokenStore _tokenStore = App.Current.Services.GetRequiredService<ITokenStore>();
    private readonly IAuthService _auth = App.Current.Services.GetRequiredService<IAuthService>();
    private PeriodsPage? _periodsPage;
    private LoginPage? _loginPage;

    public MainWindow()
    {
        Log.Information("[{LogContext}] Initializing MainWindow", LogContext);
        AppSentry.LogInfo("Initializing MainWindow");

        InitializeComponent();
        if (MainNavigation.Ribbon is not null)
        {
            MainNavigation.Ribbon.Visibility = Visibility.Collapsed;
        }

        MainNavigation.Visibility = Visibility.Collapsed;

        // Wire event dari AppNavigationView agar klik ribbon, tab, & navigasi masuk ke partial MainWindow
        MainNavigation.RibbonCommandInvoked -= OnRibbonCommand;
        MainNavigation.RibbonCommandInvoked += OnRibbonCommand;

        _ribbonTabChangedHandler = (sender, args) =>
        {
            if (args is RibbonTabChangedEventArgs tabArgs)
            {
                OnRibbonTabChanged(sender, tabArgs);
            }
            else
            {
                Log.Warning(
                    "[{LogContext}] Ignored RibbonTabChanged with unexpected args type: {ArgsType}",
                    LogContext,
                    args?.GetType().FullName ?? "null");
            }
        };

        MainNavigation.RibbonTabChanged -= _ribbonTabChangedHandler;
        MainNavigation.RibbonTabChanged += _ribbonTabChangedHandler;

        MainNavigation.NavigationRequested -= OnNavigationRequested;
        MainNavigation.NavigationRequested += OnNavigationRequested;

        Log.Debug(
            "[{LogContext}] Initial visibility set: Ribbon={RibbonVisibility}, MainNavigation={NavVisibility}",
            LogContext,
            MainNavigation.Ribbon?.Visibility,
            MainNavigation.Visibility);

        _updates = new UpdateCoordinator(SetStatus);
        GitHubUpdateService.CleanupOldExecutable();

        _tokenStore.SessionExpired += TokenStore_SessionExpired;
        Closed += MainWindow_Closed;
        Closed += (_, _) => AppSentry.Shutdown();

        // Event Loaded pada Content menjamin XamlRoot sudah siap
        if (Content is FrameworkElement rootElement)
        {
            rootElement.Loaded += RootElement_Loaded;
            Log.Debug("[{LogContext}] Subscribed to Content.Loaded ({RootType})", LogContext, rootElement.GetType().Name);
        }
        else
        {
            Log.Warning("[{LogContext}] MainWindow.Content is null or not FrameworkElement; Loaded hook skipped", LogContext);
            AppSentry.CaptureMessage("MainWindow.Content is null or not FrameworkElement", Sentry.SentryLevel.Warning);
        }
    }

    /// <summary>Menavigasi area konten di dalam MainNavigation (NavigationView).</summary>
    internal bool NavigateWorkspace(Type pageType, object? parameter = null)
    {
        var navVisibility = MainNavigation.Visibility;
        var ribbonVisibility = MainNavigation.Ribbon?.Visibility;

        try
        {
            var navigated = MainNavigation.NavigateFrame(pageType, parameter);

            if (!navigated)
            {
                Log.Warning(
                    "[{LogContext}] NavigateWorkspace returned false for {PageType} (MainNavigation={NavVisibility}, Ribbon={RibbonVisibility})",
                    LogContext,
                    pageType.FullName,
                    navVisibility,
                    ribbonVisibility);
                AppSentry.LogError("NavigateWorkspace returned false for {0}", pageType.Name);
            }
            else
            {
                Log.Information(
                    "[{LogContext}] NavigateWorkspace succeeded for {PageType} (MainNavigation={NavVisibility}, Ribbon={RibbonVisibility})",
                    LogContext,
                    pageType.FullName,
                    navVisibility,
                    ribbonVisibility);
                AppSentry.SetRoute(pageType.Name);
                AppSentry.LogInfo($"Navigated workspace to {pageType.Name}");
            }

            return navigated;
        }
        catch (Exception ex)
        {
            Log.Error(
                ex,
                "[{LogContext}] NavigateWorkspace threw for {PageType} (MainNavigation={NavVisibility}, Ribbon={RibbonVisibility})",
                LogContext,
                pageType.FullName,
                navVisibility,
                ribbonVisibility);
            AppSentry.SetRoute(pageType.Name);
            AppSentry.CaptureException(ex);
            AppSentry.LogError("NavigateWorkspace threw for {0}", pageType.Name);
            throw;
        }
    }

    private void SetStatus(string text)
    {
        if (Content is FrameworkElement rootElement &&
            rootElement.FindName(nameof(AppStatusBar)) is StatusBarView statusBarView)
        {
            statusBarView.SetStatus(text);
        }
        else
        {
            Log.Debug("[{LogContext}] AppStatusBar not found when setting status: {StatusText}", LogContext, text);
        }
    }
}