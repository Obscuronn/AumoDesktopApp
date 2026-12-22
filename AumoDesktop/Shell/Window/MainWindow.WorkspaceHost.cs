using Microsoft.UI.Xaml.Controls;
using Serilog;

namespace AumoDesktop;

public sealed partial class MainWindow
{
    private Frame? ResolveWorkspaceFrame()
    {
        // Prioritaskan host konten di bawah RibbonView/MainNavigation; hindari tebak VisualTreeHelper
        if (MainNavigation?.Content is Frame contentFrame)
        {
            return contentFrame;
        }

        return MainNavigation as Frame;
    }

    private bool TryGetWorkspaceFrame(string caller, out Frame frame)
    {
        if (MainNavigation is null)
        {
            Log.Warning("[{Context}] {Caller} gagal: MainNavigation null.", LogContext, caller);
            frame = null!;
            return false;
        }

        if (WorkspaceFrame is not { } resolved)
        {
            Log.Warning("[{Context}] {Caller} gagal: WorkspaceFrame tidak ditemukan.", LogContext, caller);
            frame = null!;
            return false;
        }

        frame = resolved;
        return true;
    }

    private static void SetWorkspacePage(Frame frame, Page page, bool reuseExisting)
    {
        if (reuseExisting && ReferenceEquals(frame.Content, page))
        {
            return;
        }

        frame.Content = page;
    }
}
