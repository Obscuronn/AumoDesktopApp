using AumoDesktop.Services;
using AumoDesktop.Services.Github;
using AumoDesktop.Services.Update;
using Microsoft.UI.Xaml;

namespace AumoDesktop.Shell.Updates;

public sealed class UpdateCoordinator
{
    private readonly Action<string> _setStatus;

    public UpdateCoordinator(Action<string> setStatus)
    {
        _setStatus = setStatus;
    }

    public async Task CheckAndPromptAsync(XamlRoot? xamlRoot, bool isManualCheck)
    {
        if (xamlRoot is null)
        {
            return;
        }

        string currentVer = GitHubUpdateService.GetCurrentVersionString();
        var wizard = new UpdateWizardDialog(currentVer, _setStatus)
        {
            XamlRoot = xamlRoot
        };

        await wizard.RunAsync(isManualCheck);
    }
}