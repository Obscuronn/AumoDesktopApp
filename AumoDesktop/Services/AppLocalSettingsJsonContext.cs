using System.Text.Json.Serialization;

namespace AumoDesktop.Services;

[JsonSerializable(typeof(Dictionary<string, string>))]
[JsonSourceGenerationOptions(WriteIndented = true)]
internal partial class AppLocalSettingsJsonContext : JsonSerializerContext
{
}
