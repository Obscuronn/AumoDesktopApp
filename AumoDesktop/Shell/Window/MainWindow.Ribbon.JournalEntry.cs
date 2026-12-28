using System.Threading.Tasks;
using AumoDesktop.Features.JournalEntry.Views;
using AumoDesktop.Shell.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace AumoDesktop;

public sealed partial class MainWindow
{
    private async Task NewAsync()
    {
        NavigateTo(AppRoute.JournalEntry, source: "Ribbon.New");

        if (GetActiveWorkspacePage() is JournalEntryPage page)
        {
            await page.StartNewEntryAsync();
            SetStatus("● Jurnal baru siap diisi.");
        }
    }

    private async Task NewJournalEntryAsync()
    {
        if (!TryGetWorkspaceFrame(nameof(NewJournalEntryAsync), out var frame))
        {
            return;
        }

        // Reuse instance jika sudah aktif, atau resolve baru lewat DI
        var page = frame.Content as JournalEntryPage
            ?? App.Current.Services.GetRequiredService<JournalEntryPage>();

        SetWorkspacePage(frame, page, reuseExisting: true);
        await page.StartNewEntryAsync();

        SetStatus("● Jurnal baru siap diisi.");
    }
}