using System;
using AumoDesktop.Services;
using AumoDesktop.Services.Github;
using AumoDesktop.Services.Updates;
using AumoDesktop.Shell.Ribbon;
using Microsoft.UI.Xaml;

namespace AumoDesktop;

public sealed partial class MainWindow
{
    private void InitializeWindow()
    {
        Log.Information("[{LogContext}] Initializing MainWindow", LogContext);
        AppSentry.LogInfo("Initializing MainWindow");

        InitializeComponent();
        HideInitialNavigation();
        WireNavigationEvents();

        _updates = new UpdateCoordinator(SetStatus);
        GitHubUpdateService.CleanupOldExecutable();

        _tokenStore.SessionExpired += TokenStore_SessionExpired;
        Closed += MainWindow_Closed;
        Closed += (_, _) => AppSentry.Shutdown();

        WireRootLoaded();
    }

    private void HideInitialNavigation()
    {
        if (MainNavigation is null)
        {
            Log.Warning("[{LogContext}] MainNavigation is null; initial visibility setup skipped", LogContext);
            return;
        }

        if (MainNavigation.Ribbon is not null)
        {
            MainNavigation.Ribbon.Visibility = Visibility.Collapsed;
        }

        MainNavigation.Visibility = Visibility.Collapsed;
        Log.Debug(
            "[{LogContext}] Initial visibility set: Ribbon={RibbonVisibility}, MainNavigation={NavVisibility}",
            LogContext, MainNavigation.Ribbon?.Visibility, MainNavigation.Visibility);
    }

    private EventHandler? _navigationRequestedHandler;

    private void WireNavigationEvents()
    {
        if (MainNavigation is null)
        {
            Log.Warning("[{LogContext}] MainNavigation is null; navigation events skipped", LogContext);
            return;
        }

        WireRibbonCommandEventSafe();

        _ribbonTabChangedHandler ??= (sender, args) =>
        {
            if (args is RibbonTabChangedEventArgs tabArgs)
            {
                OnRibbonTabChanged(sender, tabArgs);
                return;
            }

            Log.Warning(
                "[{LogContext}] Ignored RibbonTabChanged with unexpected args type: {ArgsType}",
                LogContext, args?.GetType().FullName ?? "null");
        };

        MainNavigation.RibbonTabChanged -= _ribbonTabChangedHandler;
        MainNavigation.RibbonTabChanged += _ribbonTabChangedHandler;

        _navigationRequestedHandler ??= OnNavigationRequested;
        MainNavigation.NavigationRequested -= _navigationRequestedHandler;
        MainNavigation.NavigationRequested += _navigationRequestedHandler;
    }

    private void WireRibbonCommandEventSafe()
    {
        try
        {
            WireRibbonCommandEvent();
        }
        catch (NotImplementedException ex)
        {
            Log.Warning(ex, "[{LogContext}] WireRibbonCommandEvent not implemented yet; skipped", LogContext);
        }
    }

    private void OnNavigationRequested(object? sender, EventArgs e)
    {
        throw new NotImplementedException();
    }

    private void WireRibbonCommandEvent()
    {
        throw new NotImplementedException();
    }

    private void WireRootLoaded()
    {
        if (Content is FrameworkElement rootElement)
        {
            rootElement.Loaded += RootElement_Loaded;
            Log.Debug("[{LogContext}] Subscribed to Content.Loaded ({RootType})", LogContext, rootElement.GetType().Name);
            return;
        }

        Log.Warning("[{LogContext}] MainWindow.Content is null or not FrameworkElement; Loaded hook skipped", LogContext);
        AppSentry.CaptureMessage("MainWindow.Content is null or not FrameworkElement", Sentry.SentryLevel.Warning);
    }
}