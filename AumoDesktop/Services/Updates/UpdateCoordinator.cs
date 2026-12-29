using System;
using System.Threading.Tasks;
using AumoDesktop.Services;
using AumoDesktop.Services.Github;
using AumoDesktop.Services.Updates;
using Microsoft.UI.Xaml;
using Sentry;
using Serilog;

namespace AumoDesktop.Services.Updates;

public sealed class UpdateCoordinator
{
    private const string LogContext = "UpdateCoordinator";
    private static readonly ILogger Log = Serilog.Log.ForContext<UpdateCoordinator>();

    private readonly Action<string> _setStatus;

    public UpdateCoordinator(Action<string> setStatus)
    {
        _setStatus = setStatus;
    }

    public async Task CheckAndPromptAsync(XamlRoot? xamlRoot, bool isManualCheck)
    {
        if (xamlRoot is null)
        {
            Log.Warning(
                "[{LogContext}] Skipped update check because XamlRoot is null (IsManualCheck={IsManualCheck})",
                LogContext,
                isManualCheck);
            AppSentry.CaptureMessage("UpdateCoordinator skipped: XamlRoot is null", SentryLevel.Warning);
            return;
        }

        string currentVer = GitHubUpdateService.GetCurrentVersionString();

        Log.Information(
            "[{LogContext}] Starting update check (CurrentVersion={CurrentVersion}, IsManualCheck={IsManualCheck})",
            LogContext,
            currentVer,
            isManualCheck);
        AppSentry.LogInfo($"Checking updates from v{currentVer} (manual={isManualCheck})");

        try
        {
            var wizard = new UpdateWizardDialog(currentVer, _setStatus)
            {
                XamlRoot = xamlRoot
            };

            await wizard.RunAsync(isManualCheck);

            Log.Information(
                "[{LogContext}] Update check completed (CurrentVersion={CurrentVersion}, IsManualCheck={IsManualCheck})",
                LogContext,
                currentVer,
                isManualCheck);
        }
        catch (Exception ex)
        {
            Log.Error(
                ex,
                "[{LogContext}] Update check failed (CurrentVersion={CurrentVersion}, IsManualCheck={IsManualCheck})",
                LogContext,
                currentVer,
                isManualCheck);
            AppSentry.CaptureException(ex);
            AppSentry.LogError("Update check failed on version {0}", currentVer);
            throw;
        }
    }
}