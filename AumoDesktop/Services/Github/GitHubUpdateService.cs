using System.IO;
using System.Net.Http;
using System.Reflection;
using AumoDesktop.Services.Updates;
using AumoDesktop.Services.Updates;

namespace AumoDesktop.Services.Github;

public partial class GitHubUpdateService
{
    private const string RepoOwner = "Obscuronn";
    private const string RepoName = "AumoDesktopApp";
    private const string SourceContext = "GitHubUpdateService";

    private static readonly HttpClient _httpClient = new()
    {
        DefaultRequestHeaders = { { "User-Agent", "AumoDesktop-Installer-Updater" } }
    };

    public static void CleanupOldExecutable()
    {
        try
        {
            string? currentExe = Environment.ProcessPath;
            if (string.IsNullOrEmpty(currentExe))
            {
                return;
            }
            string oldExe = currentExe + ".old";
            if (File.Exists(oldExe))
            {
                File.Delete(oldExe);
            }
        }
        catch (Exception ex)
        {
            AppLogger.Warn(SourceContext, $"Gagal menghapus file .old: {ex.Message}");
        }
    }

    public static string GetCurrentVersionString()
    {
        var infoVersion = Assembly.GetExecutingAssembly()
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion ?? "0.0.0.PC";
        int plusIndex = infoVersion.IndexOf('+');
        return plusIndex >= 0 ? infoVersion[..plusIndex] : infoVersion;
    }

    internal static async Task DownloadAndInstallAsync(UpdateInfo update, Progress<UpdateDownloadProgress> progress, CancellationToken token)
    {
        throw new NotImplementedException();
    }

    internal static async Task DownloadAndInstallAsync(UpdateInfo update, Progress<double> progress)
    {
        throw new NotImplementedException();
    }

    private static Version ParseCalVer(string tag)
    {
        string clean = tag.Trim().TrimStart('v', 'V');
        if (clean.EndsWith(".PC", StringComparison.OrdinalIgnoreCase))
        {
            clean = clean[..^3];
        }
        return Version.TryParse(clean, out var parsed) ? parsed : new Version(0, 0, 0);
    }
}