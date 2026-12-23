using System.Text.Json.Serialization;

namespace AumoDesktop.Features.ChartOfAccounts.Services;

[JsonSerializable(typeof(List<Account>))]
[JsonSerializable(typeof(ChartOfAccountsList))]
internal partial class ChartOfAccountsJsonContext : JsonSerializerContext
{
}
