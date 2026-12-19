using System;
using System.Globalization;
using System.Text.Json;

namespace AumoDesktop.Services.Api;

internal static class ApiStatusMessageMapper
{
    private const string DefaultRateLimitMessage = "Terlalu banyak permintaan, tunggu sebentar.";

    public static string Map(int statusCode, string? responseBody = null, string? fallbackMessage = null)
    {
        return statusCode switch
        {
            0 => "Server tidak dapat dihubungi",
            401 => "Sesi berakhir (ditangani handler)",
            403 => "Akses ditolak",
            404 => "Data tidak ditemukan",
            429 => BuildRateLimitMessage(responseBody),
            >= 500 and <= 599 => "Server bermasalah",
            _ => string.IsNullOrWhiteSpace(fallbackMessage)
                ? $"Permintaan gagal (HTTP {statusCode})"
                : fallbackMessage
        };
    }

    private static string BuildRateLimitMessage(string? responseBody)
    {
        var lockoutText = TryExtractLockoutEnd(responseBody);
        return string.IsNullOrWhiteSpace(lockoutText)
            ? DefaultRateLimitMessage
            : $"{DefaultRateLimitMessage} Terkunci hingga: {lockoutText}.";
    }

    private static string? TryExtractLockoutEnd(string? responseBody)
    {
        if (string.IsNullOrWhiteSpace(responseBody))
        {
            return null;
        }

        try
        {
            using var doc = JsonDocument.Parse(responseBody);
            if (!TryFindPropertyCaseInsensitive(doc.RootElement, "lockoutEnd", out var prop))
            {
                return null;
            }

            var culture = CultureInfo.GetCultureInfo("id-ID");
            if (prop.ValueKind == JsonValueKind.String)
            {
                var raw = prop.GetString()?.Trim();
                if (string.IsNullOrWhiteSpace(raw))
                {
                    return null;
                }

                return DateTimeOffset.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var dto)
                    ? dto.ToLocalTime().ToString("dd MMM yyyy HH:mm:ss", culture)
                    : raw;
            }

            if (prop.ValueKind == JsonValueKind.Number && prop.TryGetInt64(out var unixSeconds))
            {
                return DateTimeOffset.FromUnixTimeSeconds(unixSeconds).ToLocalTime()
                    .ToString("dd MMM yyyy HH:mm:ss", culture);
            }
        }
        catch (JsonException)
        {
            // Abaikan jika isi respons bukan JSON yang valid
        }

        return null;
    }

    private static bool TryFindPropertyCaseInsensitive(JsonElement element, string targetName, out JsonElement value)
    {
        value = default;
        if (element.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in element.EnumerateObject())
            {
                if (string.Equals(property.Name, targetName, StringComparison.OrdinalIgnoreCase))
                {
                    value = property.Value;
                    return true;
                }
                if (TryFindPropertyCaseInsensitive(property.Value, targetName, out value))
                {
                    return true;
                }
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in element.EnumerateArray())
            {
                if (TryFindPropertyCaseInsensitive(item, targetName, out value))
                {
                    return true;
                }
            }
        }
        return false;
    }
}