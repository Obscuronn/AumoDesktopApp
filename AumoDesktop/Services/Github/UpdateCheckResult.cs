namespace AumoDesktop.Services.Github;

public sealed record UpdateCheckResult(
    bool HasUpdate,
    bool IsError,
    string CurrentVersion,
    string Message,
    UpdateInfo? Update);