using System;
using AumoDesktop.Services;
using AumoDesktop.Shell.Status;
using Microsoft.UI.Xaml;

namespace AumoDesktop;

public sealed partial class MainWindow
{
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