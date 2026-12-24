using System.Diagnostics;
using System.Text.Json.Serialization;
using AumoDesktop.Features.Auth.Models;

namespace AumoDesktop.Features.Auth.Helpers;

[JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(AuthResponse))]
[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
internal sealed partial class AuthJsonSerializerContext : JsonSerializerContext
{
    private string GetDebuggerDisplay()
    {
        return ToString() ?? nameof(AuthJsonSerializerContext);
    }
}