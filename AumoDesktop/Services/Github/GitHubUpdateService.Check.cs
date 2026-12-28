using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace AumoDesktop.Services.Github;

public partial class GitHubUpdateService
{
    public static async Task<UpdateInfo?> CheckForUpdateAsync(CancellationToken ct = default)
    {
        try
        {
            string apiUrl = $"https://api.github.com/repos/{RepoOwner}/{RepoName}/releases?per_page=15";
            using var response = await _httpClient.GetAsync(apiUrl, ct);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(ct);
            var releases = JsonSerializer.Deserialize(json, GitHubUpdateJsonContext.Default.GitHubReleaseArray);
            if (releases is null || releases.Length == 0)
            {
                AppLogger.Info(SourceContext, "Tidak ada rilis ditemukan di GitHub Releases.");
                return null;
            }

            var latestPcRelease = releases.FirstOrDefault(r =>
                !r.Draft && !r.Prerelease && r.TagName.EndsWith(".PC", StringComparison.OrdinalIgnoreCase));
            if (latestPcRelease is null)
            {
                AppLogger.Info(SourceContext, "Tidak ada rilis publik berakhiran .PC yang ditemukan.");
                return null;
            }

            if (ParseCalVer(latestPcRelease.TagName) <= ParseCalVer(GetCurrentVersionString()))
            {
                return null;
            }

            var portableAsset = latestPcRelease.Assets.FirstOrDefault(a =>
                a.Name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) &&
                a.Name.StartsWith("Setup", StringComparison.OrdinalIgnoreCase));
            if (portableAsset is null)
            {
                AppLogger.Warn(SourceContext, $"Rilis {latestPcRelease.TagName} lebih baru, tapi Setup*.exe tidak ada.");
                return null;
            }

            AppLogger.Info(SourceContext, $"Update tersedia: {latestPcRelease.TagName} ({portableAsset.Name}).");
            return new UpdateInfo
            {
                VersionTag = latestPcRelease.TagName,
                ReleaseNotes = latestPcRelease.Body ?? "Pembaruan versi terbaru tersedia.",
                DownloadUrl = portableAsset.BrowserDownloadUrl,
                FileName = portableAsset.Name,
                SizeBytes = portableAsset.Size > 0 ? portableAsset.Size : null
            };
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            AppLogger.Error(SourceContext, "Gagal mengecek update dari GitHub Releases.", ex);
            throw;
        }
    }
}