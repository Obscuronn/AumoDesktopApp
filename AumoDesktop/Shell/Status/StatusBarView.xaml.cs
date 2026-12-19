using System;
using AumoDesktop.Services.Api;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace AumoDesktop.Shell.Status;

public sealed partial class StatusBarView : UserControl
{
    public enum BackendState
    {
        Connected,
        Connecting,
        Disconnected
    }

    private string _baseUrl = ApiConfig.BaseUrl;
    private string _route = "/";

    public StatusBarView()
    {
        InitializeComponent();
        SetBackendRoute(_baseUrl, _route);
    }

    public void SetStatus(string text)
    {
        if (FindName("StatusText") is TextBlock statusText)
        {
            statusText.Text = text;
        }
    }

    public void SetBackendRoute(string? baseUrl, string? route = null)
    {
        if (!string.IsNullOrWhiteSpace(baseUrl))
        {
            _baseUrl = baseUrl.TrimEnd('/');
        }

        if (route is not null)
        {
            var cleaned = route.Trim();
            _route = string.IsNullOrEmpty(cleaned)
                ? "/"
                : (cleaned.StartsWith('/') ? cleaned : "/" + cleaned);
        }

        var fullUrl = $"{_baseUrl}{_route}";
        if (FindName("BackendRouteText") is TextBlock backendRouteText)
        {
            backendRouteText.Text = FormatCompactRoute(_baseUrl, _route);
        }
        if (FindName("BackendStatusPill") is Microsoft.UI.Xaml.DependencyObject backendStatusPill)
        {
            ToolTipService.SetToolTip(backendStatusPill, $"Backend: {fullUrl}");
        }
    }

    public void SetBackendStatus(BackendState state, string? route = null, string? label = null)
    {
        if (route is not null)
        {
            SetBackendRoute(_baseUrl, route);
        }

        switch (state)
        {
            case BackendState.Connected:
                ApplyAppearance(
                    Color.FromArgb(255, 16, 185, 129), // Emerald 500
                    "\uE753",                        // Cloud
                    label ?? "Terhubung");
                break;

            case BackendState.Connecting:
                ApplyAppearance(
                    Color.FromArgb(255, 245, 158, 11), // Amber 500
                    "\uE895",                        // Sync
                    label ?? "Menghubungkan");
                break;

            case BackendState.Disconnected:
                ApplyAppearance(
                    Color.FromArgb(255, 239, 68, 68),  // Rose 500
                    "\uE7BA",                        // Warning
                    label ?? "Terputus");
                break;
        }
    }

    private void ApplyAppearance(Color color, string glyph, string label)
    {
        var brush = new SolidColorBrush(color);
        if (FindName("BackendStatusDot") is Microsoft.UI.Xaml.Shapes.Shape backendStatusDot)
        {
            backendStatusDot.Fill = brush;
        }
        if (FindName("BackendStatusIcon") is FontIcon backendStatusIcon)
        {
            backendStatusIcon.Foreground = brush;
            backendStatusIcon.Glyph = glyph;
        }
        if (FindName("BackendStatusText") is TextBlock backendStatusText)
        {
            backendStatusText.Text = label;
        }
    }

    private static string FormatCompactRoute(string baseUrl, string route)
    {
        if (Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri))
        {
            var host = uri.IsDefaultPort ? uri.Host : $"{uri.Host}:{uri.Port}";
            return route == "/" ? host : $"{host}{route}";
        }

        return route == "/" ? baseUrl : $"{baseUrl}{route}";
    }
}