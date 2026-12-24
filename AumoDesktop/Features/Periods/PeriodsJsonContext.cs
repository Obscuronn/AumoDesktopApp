using System.Diagnostics;
using System.Text.Json.Serialization;
using AumoDesktop.Features.Periods.Models;

namespace AumoDesktop.Features.Periods.Services;

[JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(List<PeriodItem>))]
[JsonSerializable(typeof(GetPeriodsResponse))]
[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
internal sealed partial class PeriodsJsonContext : JsonSerializerContext
{
    private string GetDebuggerDisplay() => ToString() ?? string.Empty;
}
