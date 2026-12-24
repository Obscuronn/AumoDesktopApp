using Microsoft.UI.Xaml.Controls;
using Serilog;

namespace AumoDesktop;

public sealed partial class MainWindow
{
    private Frame? ResolveWorkspaceFrame()
    {
        if (MainNavigation is null)
        {
            return null;
        }

        if (MainNavigation.CurrentFrame is { } currentFrame)
        {
            return currentFrame;
        }

        return MainNavigation.FindName("ContentFrame") as Frame;
    }

    private bool TryGetWorkspaceFrame(string caller, out Frame frame)
    {
        if (MainNavigation is null)
        {
            Log.Warning("[{Context}] {Caller} gagal: MainNavigation null.", LogContext, caller);
            frame = null!;
            return false;
        }

        if (ResolveWorkspaceFrame() is not { } resolved)
        {
            Log.Warning("[{Context}] {Caller} gagal: ContentFrame di MainNavigation tidak ditemukan.", LogContext, caller);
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