namespace AumoDesktop.Features.About;

public sealed class ReleaseUpdaterService(AppVersionService versionService)
{
    private AboutStatusState _statusState = new();

    public AboutStatusState StatusState => _statusState;

    public AboutStatusState ResetStatusState()
    {
        _statusState = new AboutStatusState(Checking: false, StatusMessage: null, IsError: false);
        return _statusState;
    }

    public AboutStatusState RefreshVersionInfo(string? overrideVersion = null)
    {
        var version = string.IsNullOrWhiteSpace(overrideVersion)
            ? versionService.GetCurrentVersion()
            : overrideVersion.TrimStart('v', 'V');

        _statusState = new AboutStatusState(
            Checking: false,
            StatusMessage: $"Aumo Finance Desktop v{version} — berjalan di Windows.",
            IsError: false);

        return _statusState;
    }
}