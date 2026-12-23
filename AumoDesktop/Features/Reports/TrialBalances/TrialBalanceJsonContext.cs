using System.Diagnostics;
using System.Text.Json.Serialization;
using AumoDesktop.Features.Reports.TrialBalances.Models;

namespace AumoDesktop.Features.Reports.TrialBalances.Services;

[JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(RawTrialRow), GenerationMode = JsonSourceGenerationMode.Metadata)]
[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
internal partial class TrialBalanceJsonContext : JsonSerializerContext
{
    private string GetDebuggerDisplay()
    {
        return ToString() ?? string.Empty;
    }
}
