using System;
using Microsoft.UI.Xaml.Controls;
using Serilog;

namespace AumoDesktop.Shell.Navigation;

public sealed partial class NavigationView
{
    /// <summary>Menavigasi ContentFrame ke tipe halaman yang diberikan.</summary>
    public bool NavigateFrame(Type pageType, object? parameter = null)
    {
        if (pageType is null)
        {
            Log.Warning("[{Context}] NavigateFrame dibatalkan: pageType null.", LogContext);
            return false;
        }

        try
        {
            bool navigated = ContentFrame.Navigate(pageType, parameter);
            Log.Information(
                "[{Context}] NavigateFrame -> {PageType} (result={Navigated}, content={ContentType})",
                LogContext,
                pageType.Name,
                navigated,
                ContentFrame.Content?.GetType().Name ?? "null");
            return navigated;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "[{Context}] NavigateFrame exception untuk {PageType}.", LogContext, pageType.Name);
            return false;
        }
    }

    /// <summary>Mengosongkan halaman aktif tanpa merusak visual tree NavigationView.</summary>
    public void ClearFrame()
    {
        ContentFrame.Content = null;
        Log.Debug("[{Context}] ContentFrame dikosongkan.", LogContext);
    }

    /// <summary>Membuka atau menutup panel navigasi overlay di atas konten.</summary>
    public void SetPaneOpen(bool isOpen) => RootNavigationView.IsPaneOpen = isOpen;

    /// <summary>Membalik status buka/tutup panel navigasi overlay.</summary>
    public void TogglePane() => RootNavigationView.IsPaneOpen = !RootNavigationView.IsPaneOpen;
}