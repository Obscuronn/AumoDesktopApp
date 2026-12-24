using System.Diagnostics;
using System.Text.Json.Serialization;
using AumoDesktop.Features.Reports.TrialBalances.Models;

namespace AumoDesktop.Features.Reports.TrialBalances.Services;

[JsonSerializable(typeof(RawTrialRow), GenerationMode = JsonSourceGenerationMode.Metadata)]
[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
internal sealed partial class TrialBalanceJsonContext : JsonSerializerContext
{
    private string GetDebuggerDisplay()
    {
        return ToString() ?? string.Empty;
    }
}
