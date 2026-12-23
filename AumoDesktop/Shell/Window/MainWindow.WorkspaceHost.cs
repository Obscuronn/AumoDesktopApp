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
using Microsoft.UI.Xaml.Controls;
using Serilog;
using StatusBarView = AumoDesktop.Shell.Status.StatusBarView;

namespace AumoDesktop;

public sealed partial class MainWindow
{
    private Frame? ResolveWorkspaceFrame()
    {
        // Hindari mengakses ContentFrame yang tidak tersedia secara publik.
        if (MainNavigation?.Content is Frame fallbackFrame)
        {
            return fallbackFrame;
        }

        return WorkspaceFrame;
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