using System;
using AumoDesktop.Services;
using AumoDesktop.Services.Github;
using AumoDesktop.Services.Updates;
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

    private static readonly SolidColorBrush UpdateBrush =
        new(Color.FromArgb(255, 56, 189, 248)); // sky-400

    private UpdateInfo? _pendingUpdate;
    private bool _isInstalling;

    public event EventHandler<UpdateInfo>? UpdateRequested;

    public AboutReleaseStatusCard()
    {
        InitializeComponent();

        if (FindName("UpdateActionButton") is Button updateBtn)
        {
            updateBtn.Click += OnUpdateActionButtonClick;
        }

        var currentVersion = GitHubUpdateService.GetCurrentVersionString();
        UpdateStatus(currentVersion, checking: false, isError: false, statusMessage: null);
    }

    public void UpdateStatus(
        string? version,
        bool checking,
        bool isError,
        string? statusMessage)
    {
        var appVersion = string.IsNullOrWhiteSpace(version)
            ? GitHubUpdateService.GetCurrentVersionString()
            : version;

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
                if (isError)
                {
                    statusIcon.Glyph = "\uEA39";
                    statusIcon.Foreground = ErrorBrush;
                }
                else if (_pendingUpdate is not null)
                {
                    statusIcon.Glyph = "\uE896"; // download/update icon
                    statusIcon.Foreground = UpdateBrush;
                }
                else
                {
                    statusIcon.Glyph = "\uE73E";
                    statusIcon.Foreground = SuccessBrush;
                }
            }
        }

        if (FindName("UpdateActionButton") is Button updateBtn)
        {
            updateBtn.Visibility = (!checking && !_isInstalling && _pendingUpdate is not null)
                ? Visibility.Visible
                : Visibility.Collapsed;
            updateBtn.IsEnabled = !_isInstalling;
        }
    }

    public void UpdateStatus(AboutStatusState state, string? version = null)
        => UpdateStatus(version, state.Checking, state.IsError, state.StatusMessage);

    public void ApplyUpdateCheckResult(UpdateCheckResult result)
    {
        _pendingUpdate = result.HasUpdate ? result.Update : null;
        _isInstalling = false;

        SetDownloadProgress(visible: false, percentage: 0);
        UpdateStatus(
            version: result.CurrentVersion,
            checking: false,
            isError: result.IsError,
            statusMessage: result.Message);
    }

    public void SetDownloadProgress(bool visible, double percentage, string? message = null)
    {
        _isInstalling = visible;

        if (FindName("DownloadProgressBar") is ProgressBar progressBar)
        {
            progressBar.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
            progressBar.Value = Math.Clamp(percentage, 0, 100);
        }

        if (FindName("UpdateActionButton") is Button updateBtn)
        {
            updateBtn.IsEnabled = !visible;
            updateBtn.Visibility = (!visible && _pendingUpdate is not null)
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        if (message is not null)
        {
            UpdateStatus(
                version: GitHubUpdateService.GetCurrentVersionString(),
                checking: false,
                isError: false,
                statusMessage: message);
        }
    }

    private void OnUpdateActionButtonClick(object sender, RoutedEventArgs e)
    {
        if (_pendingUpdate is not null && !_isInstalling)
        {
            UpdateRequested?.Invoke(this, _pendingUpdate);
        }
    }
}