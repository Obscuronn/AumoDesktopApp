using System.Diagnostics;
using System.Text.Json.Serialization;

namespace AumoDesktop.Services;

[JsonSerializable(typeof(Dictionary<string, string>))]
[JsonSourceGenerationOptions(WriteIndented = true)]
[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
internal sealed partial class AppLocalSettingsJsonContext : JsonSerializerContext
{
    private string GetDebuggerDisplay()
    {
        return ToString()!;
    }
}
