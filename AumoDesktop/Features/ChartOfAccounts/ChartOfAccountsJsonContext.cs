using System.Diagnostics;
using System.Text.Json.Serialization;

namespace AumoDesktop.Features.ChartOfAccounts.Services;

[JsonSerializable(typeof(List<Account>))]
[JsonSerializable(typeof(ChartOfAccountsList))]
[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
internal sealed partial class ChartOfAccountsJsonContext : JsonSerializerContext
{
    private string GetDebuggerDisplay()
    {
        return ToString() ?? string.Empty;
    }
}
