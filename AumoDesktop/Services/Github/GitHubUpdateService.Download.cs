using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AumoDesktop.Services.Updates;

namespace AumoDesktop.Services.Github;

public partial class GitHubUpdateService
{
    public static async Task DownloadAndInstallAsync(
        UpdateInfo update,
        IProgress<UpdateDownloadProgress>? progress = null,
        CancellationToken ct = default)
    {
        string installerPath = Path.Combine(Path.GetTempPath(), update.FileName);
        try
        {
            using var response = await _httpClient.GetAsync(
                update.DownloadUrl, HttpCompletionOption.ResponseHeadersRead, ct);
            response.EnsureSuccessStatusCode();

            long? totalBytes = response.Content.Headers.ContentLength ?? update.SizeBytes;
            await using var contentStream = await response.Content.ReadAsStreamAsync(ct);
            await using (var fs = new FileStream(installerPath, FileMode.Create, FileAccess.Write, FileShare.None, 8192, true))
            {
                var buffer = new byte[8192];
                long totalRead = 0;
                int bytesRead;
                while ((bytesRead = await contentStream.ReadAsync(buffer, ct)) > 0)
                {
                    await fs.WriteAsync(buffer.AsMemory(0, bytesRead), ct);
                    totalRead += bytesRead;
                    progress?.Report(new UpdateDownloadProgress(totalRead, totalBytes));
                }
            }

            StartInstallerAndExit(installerPath, update.FileName);
        }
        catch (Exception ex)
        {
            if (ex is not OperationCanceledException)
            {
                AppLogger.Error(SourceContext, $"Gagal mengunduh/menjalankan '{update.FileName}'.", ex);
            }
            if (File.Exists(installerPath)) { try { File.Delete(installerPath); } catch { } }
            throw;
        }
    }

    private static void StartInstallerAndExit(string installerPath, string fileName)
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = installerPath,
                Arguments = "/VERYSILENT /SUPPRESSMSGBOXES /SP- /CLOSEAPPLICATIONS",
                UseShellExecute = true,
                Verb = "runas"
            });
        }
        catch (Win32Exception ex) when (ex.NativeErrorCode == 1223)
        {
            AppLogger.Warn(SourceContext, "Pemasangan dibatalkan: izin Administrator tidak diberikan.");
            throw new InvalidOperationException("Pemasangan dibatalkan: izin Administrator tidak diberikan.");
        }
        AppLogger.FlushAndClose();
        Environment.Exit(0);
    }
}