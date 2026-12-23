using System.Text.Json.Serialization;
using AumoDesktop.Features.Auth.Models;

namespace AumoDesktop.Features.Auth.Helpers;

[JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(AuthResponse))]
internal partial class AuthJsonSerializerContext : JsonSerializerContext
{
}