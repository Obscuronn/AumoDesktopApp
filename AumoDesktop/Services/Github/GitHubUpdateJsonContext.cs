using System.Diagnostics;
using System.Text.Json.Serialization;

namespace AumoDesktop.Services.Github;

[JsonSerializable(typeof(GitHubRelease[]))]
[JsonSerializable(typeof(GitHubRelease))]
[JsonSerializable(typeof(GitHubAsset[]))]
[JsonSerializable(typeof(GitHubAsset))]
[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
internal sealed partial class GitHubUpdateJsonContext : JsonSerializerContext
{
    private string GetDebuggerDisplay()
    {
        return ToString() ?? string.Empty;
    }
}
