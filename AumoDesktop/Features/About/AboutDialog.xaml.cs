using System;
using System.Threading.Tasks;
using AumoDesktop.Services;
using AumoDesktop.Services.Github;
using AumoDesktop.Services.Updates;
using AumoDesktop.Services.Updates;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AumoDesktop.Features.About;

public sealed partial class AboutDialog : ContentDialog
{
    private readonly string _version;
    private bool _isChecking;
    private bool _isInstalling;
    private UpdateInfo? _pendingUpdate;

    public AboutDialog()
    {
        InitializeComponent();

        _version = GitHubUpdateService.GetCurrentVersionString();

        if (FindName("StatusCard") is AboutReleaseStatusCard card)
        {
            card.UpdateRequested += OnUpdateRequested;
        }

        UpdateStatusCard(checking: false, isError: false, message: string.Empty);
        Opened += async (_, _) => await RefreshVersionInfoAsync();
    }

    private async void OnRefreshClick(object sender, RoutedEventArgs e)
        => await RefreshVersionInfoAsync();

    private async Task RefreshVersionInfoAsync()
    {
        if (_isChecking || _isInstalling)
        {
            return;
        }

        SetCheckingState(checking: true, message: "Memeriksa rilis di GitHub...", isError: false);

        try
        {
            var update = await GitHubUpdateService.CheckForUpdateAsync();
            _pendingUpdate = update;

            if (update is not null)
            {
                SetCheckingState(
                    checking: false,
                    message: $"Update {update.VersionTag} tersedia ({update.FileName}).",
                    isError: false);
            }
            else
            {
                SetCheckingState(
                    checking: false,
                    message: $"Aumo Finance Desktop v{_version} — sudah versi terbaru.",
                    isError: false);
            }
        }
        catch (Exception ex)
        {
            _pendingUpdate = null;
            SetCheckingState(
                checking: false,
                message: $"Gagal memeriksa rilis: {ex.Message}",
                isError: true);
        }
    }

    private async void OnUpdateRequested(object? sender, UpdateInfo update)
    {
        if (_isChecking || _isInstalling)
        {
            return;
        }

        _isInstalling = true;
        SetControlsEnabled(enabled: false);

        var progress = new Progress<double>(pct =>
        {
            if (FindName("StatusCard") is AboutReleaseStatusCard card)
            {
                card.SetDownloadProgress(
                    visible: true,
                    percentage: pct,
                    message: $"Mengunduh {update.FileName} ({pct:0}%)...");
            }
        });

        try
        {
            if (FindName("StatusCard") is AboutReleaseStatusCard card)
            {
                card.SetDownloadProgress(
                    visible: true,
                    percentage: 0,
                    message: $"Menyiapkan unduhan {update.VersionTag}...");
            }

            await GitHubUpdateService.DownloadAndInstallAsync(update, progress);
        }
        catch (Exception ex)
        {
            _isInstalling = false;

            if (FindName("StatusCard") is AboutReleaseStatusCard card)
            {
                card.SetDownloadProgress(visible: false, percentage: 0);
            }

            SetControlsEnabled(enabled: true);
            UpdateStatusCard(checking: false, isError: true, message: ex.Message);
        }
    }

    private void SetCheckingState(bool checking, string message, bool isError)
    {
        _isChecking = checking;
        SetControlsEnabled(enabled: !checking && !_isInstalling);

        if (FindName("RefreshIcon") is FrameworkElement refreshIcon)
        {
            refreshIcon.Visibility = checking ? Visibility.Collapsed : Visibility.Visible;
        }

        if (FindName("RefreshRing") is ProgressRing refreshRing)
        {
            refreshRing.IsActive = checking;
            refreshRing.Visibility = checking ? Visibility.Visible : Visibility.Collapsed;
        }

        if (FindName("RefreshText") is TextBlock refreshText)
        {
            refreshText.Text = checking ? "Memeriksa..." : "Cek Update";
        }

        UpdateStatusCard(checking, isError, message);
    }

    private void SetControlsEnabled(bool enabled)
    {
        if (FindName("RefreshButton") is Button refreshButton)
        {
            refreshButton.IsEnabled = enabled;
        }

        IsPrimaryButtonEnabled = enabled;
        IsSecondaryButtonEnabled = enabled;
    }

    private void UpdateStatusCard(bool checking, bool isError, string message)
    {
        if (FindName("StatusCard") is AboutReleaseStatusCard card)
        {
            card.UpdateStatus(_version, checking, isError, message);
            return;
        }

        if (FindName("StatusCard") is not FrameworkElement statusCard)
        {
            return;
        }

        statusCard.GetType()
            .GetMethod("UpdateStatus", new[] { typeof(string), typeof(bool), typeof(bool), typeof(string) })?
            .Invoke(statusCard, new object[] { _version, checking, isError, message });
    }
}