using AumoDesktop.Services;
using AumoDesktop.Services.Github;
using AumoDesktop.Services.Updates;
using Microsoft.UI.Xaml.Controls;

namespace AumoDesktop.Services.Updates;

public sealed partial class UpdateWizardDialog
{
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

        var sizeLabel = FormatUpdateSize(_update);
        _setStatus($"● Pembaruan ditemukan: {_update.VersionTag}{sizeLabel}");
        SetStep(UpdateWizardStep.Available,
            $"Versi saat ini: v{_currentVersion} → Versi baru: {_update.VersionTag}{sizeLabel}");
        await (dialogTask ?? ShowAsync().AsTask());
    }

    private static string FormatUpdateSize(UpdateInfo update)
    {
        // Sesuaikan nama properti ukuran di UpdateInfo (mis. SizeBytes / AssetSizeBytes)
        long? size = update.SizeBytes;
        return size is > 0 ? $" ({UpdateDownloadProgress.FormatBytes(size.Value)})" : string.Empty;
    }
}