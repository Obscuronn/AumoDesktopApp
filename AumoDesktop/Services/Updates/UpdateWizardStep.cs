namespace AumoDesktop.Services.Updates;

internal enum UpdateWizardStep
{
    Checking,
    Available,
    Downloading,
    Installing,
    Error,
    UpToDate
}