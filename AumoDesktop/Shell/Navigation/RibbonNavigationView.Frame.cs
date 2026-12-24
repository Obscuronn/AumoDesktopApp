using System;
using Microsoft.UI.Xaml.Controls;
using Serilog;

namespace AumoDesktop.Shell.Navigation;

public sealed partial class AppNavigationView
{
    private Frame? _contentFrame;

    private Frame? ResolveContentFrame()
    {
        if (_contentFrame is { } cached)
        {
            return cached;
        }

        if (ContentFrame is { } generatedFrame)
        {
            _contentFrame = generatedFrame;
            return _contentFrame;
        }

        if (FindName("ContentFrame") is Frame namedFrame)
        {
            _contentFrame = namedFrame;
            return _contentFrame;
        }

        if (RootNavigationView.Content is Frame directFrame)
        {
            _contentFrame = directFrame;
            return _contentFrame;
        }

        return null;
    }

    /// <summary>Menavigasi ContentFrame ke tipe halaman yang diberikan.</summary>
    public bool NavigateFrame(Type pageType, object? parameter = null)
    {
        if (pageType is null)
        {
            Log.Warning("[{Context}] NavigateFrame dibatalkan: pageType null.", LogContext);
            return false;
        }

        Frame? frame = ResolveContentFrame();
        if (frame is null)
        {
            Log.Warning("[{Context}] NavigateFrame dibatalkan: ContentFrame null.", LogContext);
            return false;
        }

        try
        {
            bool navigated = frame.Navigate(pageType, parameter);
            Log.Information(
                "[{Context}] NavigateFrame -> {PageType} (result={Navigated}, content={ContentType})",
                LogContext,
                pageType.Name,
                navigated,
                frame.Content?.GetType().Name ?? "null");
            return navigated;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "[{Context}] NavigateFrame exception untuk {PageType}.", LogContext, pageType.Name);
            return false;
        }
    }

    /// <summary>Mengosongkan halaman aktif tanpa merusak visual tree AppNavigationView.</summary>
    public void ClearFrame()
    {
        Frame? frame = ResolveContentFrame();
        if (frame is null)
        {
            return;
        }

        frame.Content = null;
        Log.Debug("[{Context}] ContentFrame dikosongkan.", LogContext);
    }

    /// <summary>Membuka atau menutup panel navigasi overlay di atas konten.</summary>
    public void SetPaneOpen(bool isOpen) => RootNavigationView.IsPaneOpen = isOpen;

    /// <summary>Membalik status buka/tutup panel navigasi overlay.</summary>
    public void TogglePane() => RootNavigationView.IsPaneOpen = !RootNavigationView.IsPaneOpen;
}