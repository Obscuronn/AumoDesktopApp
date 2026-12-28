using System.Reflection;
using Windows.ApplicationModel;

namespace AumoDesktop.Features.About;

public sealed class AppVersionService
{
    public const string FallbackVersion = "6.1.1 (Benahi ini)";

    public string GetCurrentVersion()
    {
        try
        {
            var v = Package.Current.Id.Version;
            if (v.Major > 0 || v.Minor > 0 || v.Build > 0)
            {
                return $"{v.Major}.{v.Minor}.{v.Build}";
            }
        }
        catch
        {
            // Unpackaged app fallback
        }

        var assemblyVersion = Assembly.GetEntryAssembly()?.GetName().Version;
        return assemblyVersion is { Major: > 0 }
            ? $"{assemblyVersion.Major}.{assemblyVersion.Minor}.{assemblyVersion.Build}"
            : FallbackVersion;
    }
}