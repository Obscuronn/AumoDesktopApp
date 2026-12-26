using AumoDesktop.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AumoDesktop.Shell.Updates;

public sealed partial class UpdateWizardDialog
{
    private readonly string _currentVersion;
    private readonly Action<string> _setStatus;
    private readonly CancellationTokenSource _cts = new();
    private UpdateInfo? _update;
    private bool _isCompleted;

    public UpdateWizardDialog(string currentVersion, Action<string> setStatus)
    {
        _currentVersion = currentVersion;
        _setStatus = setStatus;
        InitializeLayout();
        PrimaryButtonClick += OnPrimaryButtonClick;
        Closing += OnClosing;
    }

    public async Task RunAsync(bool isManualCheck)
    {
        SetStep(UpdateWizardStep.Checking, "Mengecek pembaruan di GitHub...");
        _setStatus($"● Mengecek pembaruan (v{_currentVersion})...");
        Task<ContentDialogResult>? dialogTask = isManualCheck ? ShowAsync().AsTask() : null;
        try { _update = await GitHubUpdateService.CheckForUpdateAsync(); }
        catch (Exception ex)
        {
            if (!isManualCheck)
            {
                return;
            }
            SetStep(UpdateWizardStep.Error, $"Gagal mengecek pembaruan:\n{ex.Message}");
            _setStatus("● Gagal mengecek pembaruan.");
            await dialogTask!;
            return;
        }
        if (_update is null)
        {
            _setStatus($"● Aplikasi sudah versi terbaru (v{_currentVersion}).");
            if (!isManualCheck)
            {
                return;
            }
            SetStep(UpdateWizardStep.UpToDate, $"Anda sudah menggunakan versi terbaru (v{_currentVersion}).");
            await dialogTask!;
            return;
        }
        _setStatus($"● Pembaruan ditemukan: {_update.VersionTag}");
        SetStep(UpdateWizardStep.Available, $"Versi saat ini: v{_currentVersion} → Versi baru: {_update.VersionTag}");
        await (dialogTask ?? ShowAsync().AsTask());
    }

    private async void OnPrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
    {
        if (_update is null || _progressBar.Visibility == Visibility.Visible)
        {
            return;
        }
        args.Cancel = true;
        if (_ackCheck.Visibility == Visibility.Visible && _ackCheck.IsChecked != true)
        {
            _bodyText.Text = "Centang konfirmasi terlebih dahulu sebelum melanjutkan unduhan.";
            return;
        }
        SetStep(UpdateWizardStep.Downloading, $"Mengunduh {_update.FileName}...");
        CloseButtonText = "Batalkan";
        var progress = new Progress<double>(pct => { _progressBar.Value = pct; _progressText.Text = $"Mengunduh... {pct:F0}%"; });
        try
        {
            _setStatus($"● Mengunduh {_update.VersionTag}...");
            await GitHubUpdateService.DownloadAndInstallAsync(_update, progress);
            _isCompleted = true;
            SetStep(UpdateWizardStep.Installing, "Unduhan selesai. Menjalankan installer dan menutup aplikasi...");
            await Task.Delay(800);
            Hide();
        }
        catch (Exception ex)
        {
            CloseButtonText = "Tutup";
            SetStep(UpdateWizardStep.Error, $"Gagal memperbarui:\n{ex.Message}");
            _setStatus("● Gagal memperbarui.");
        }
    }

    private void OnClosing(ContentDialog sender, ContentDialogClosingEventArgs args)
    {
        if (!_isCompleted && _progressBar.Visibility == Visibility.Visible && !_cts.IsCancellationRequested)
        {
            _cts.Cancel();
        }
    }
}