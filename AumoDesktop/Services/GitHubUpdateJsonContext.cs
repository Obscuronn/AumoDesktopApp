using System.Text.Json.Serialization;

namespace AumoDesktop.Services;

[JsonSerializable(typeof(GitHubRelease[]))]
[JsonSerializable(typeof(GitHubRelease))]
[JsonSerializable(typeof(GitHubAsset[]))]
[JsonSerializable(typeof(GitHubAsset))]
internal partial class GitHubUpdateJsonContext : JsonSerializerContext
{
}
