namespace AumoDesktop.Services.Updates;

public readonly record struct UpdateDownloadProgress(long BytesReceived, long? TotalBytes)
{
    public double? Percent =>
        TotalBytes is > 0 ? Math.Clamp(BytesReceived * 100.0 / TotalBytes.Value, 0, 100) : null;

    public static string FormatBytes(long bytes)
    {
        const double mb = 1024 * 1024;
        const double kb = 1024;
        if (bytes >= mb)
        {
            return $"{bytes / mb:F1} MB";
        }

        if (bytes >= kb)
        {
            return $"{bytes / kb:F0} KB";
        }

        return $"{bytes} B";
    }

    public string ToDisplayText()
    {
        var received = FormatBytes(BytesReceived);
        if (TotalBytes is > 0)
        {
            var total = FormatBytes(TotalBytes.Value);
            return $"Mengunduh... {received} / {total} ({Percent:F0}%)";
        }
        return $"Mengunduh... {received}";
    }
}