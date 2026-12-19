namespace AumoDesktop.Features.About;

public sealed record AboutModalProps(
    bool Open,
    Action OnClose);

public sealed record AboutStatusState(
    bool Checking = false,
    string? StatusMessage = null,
    bool IsError = false);