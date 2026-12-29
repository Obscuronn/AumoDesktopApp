using AumoDesktop.Services;
using AumoDesktop.Services.Github;
using AumoDesktop.Services.Updates;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AumoDesktop.Services.Updates;

public sealed partial class UpdateWizardDialog
{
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

        SetStep(UpdateWizardStep.Downloading, $"Mengunduh {_update.FileName}{FormatUpdateSize(_update)}...");
        CloseButtonText = "Batalkan";
        var progress = new Progress<AumoDesktop.Services.Updates.UpdateDownloadProgress>(ApplyDownloadProgress);

        try
        {
            _setStatus($"● Mengunduh {_update.VersionTag}...");
            await GitHubUpdateService.DownloadAndInstallAsync(_update, progress, _cts.Token);
            _isCompleted = true;
            SetStep(UpdateWizardStep.Installing, "Unduhan selesai. Menjalankan installer dan menutup aplikasi...");
            await Task.Delay(800);
            Hide();
        }
        catch (OperationCanceledException)
        {
            CloseButtonText = "Tutup";
            _setStatus("● Unduhan dibatalkan.");
        }
        catch (Exception ex)
        {
            CloseButtonText = "Tutup";
            System.Diagnostics.Debug.WriteLine(ex.ToString());
            var detail = ex.InnerException is not null
                ? $"{ex.Message} ({ex.InnerException.Message})"
                : ex.Message;
            SetStep(UpdateWizardStep.Error, $"Gagal memperbarui:\n{detail}");
            _setStatus("● Gagal memperbarui.");
        }
    }

    private void ApplyDownloadProgress(AumoDesktop.Services.Updates.UpdateDownloadProgress p)
    {
        _progressBar.IsIndeterminate = p.Percent is null;
        if (p.Percent is not null)
        {
            _progressBar.Value = p.Percent.Value;
        }
        _progressText.Text = p.ToDisplayText();
    }
}