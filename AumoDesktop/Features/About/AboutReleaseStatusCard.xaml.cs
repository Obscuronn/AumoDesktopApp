using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace AumoDesktop.Features.About;

public sealed partial class AboutReleaseStatusCard : UserControl
{
    private static readonly SolidColorBrush ErrorBrush =
        new(Color.FromArgb(255, 251, 113, 133)); // rose-400

    private static readonly SolidColorBrush SuccessBrush =
        new(Color.FromArgb(255, 52, 211, 153)); // emerald-400

    public AboutReleaseStatusCard()
    {
        InitializeComponent();
        UpdateStatus("6.1.1", checking: false, isError: false, statusMessage: null);
    }

    public void UpdateStatus(
        string? version,
        bool checking,
        bool isError,
        string? statusMessage)
    {
        var appVersion = string.IsNullOrWhiteSpace(version) ? "6.1.1" : version;
        var defaultMessage = $"Aumo Finance Desktop v{appVersion} — berjalan di Windows.";

        if (FindName("StatusMessageBlock") is TextBlock statusMessageBlock)
        {
            statusMessageBlock.Text = string.IsNullOrWhiteSpace(statusMessage)
                ? defaultMessage
                : statusMessage;
        }

        if (FindName("CheckingRing") is ProgressRing checkingRing)
        {
            checkingRing.IsActive = checking;
            checkingRing.Visibility = checking ? Visibility.Visible : Visibility.Collapsed;
        }
        if (FindName("StatusIcon") is FontIcon statusIcon)
        {
            statusIcon.Visibility = checking ? Visibility.Collapsed : Visibility.Visible;

            if (!checking)
            {
                statusIcon.Glyph = isError ? "\uEA39" : "\uE73E";
                statusIcon.Foreground = isError ? ErrorBrush : SuccessBrush;
            }
        }
    }

    public void UpdateStatus(AboutStatusState state, string? version = null)
        => UpdateStatus(version, state.Checking, state.IsError, state.StatusMessage);
}