using System.Threading.Tasks;
using AumoDesktop.Features.JournalEntry.Views;
using Microsoft.Extensions.DependencyInjection;

namespace AumoDesktop;

public sealed partial class MainWindow
{
    private async Task NewAsync()
    {
        if (!TryGetWorkspaceFrame(nameof(NewAsync), out var frame))
        {
            return;
        }

        var page = frame.Content as JournalEntryPage
            ?? App.Current.Services.GetRequiredService<JournalEntryPage>();

        SetWorkspacePage(frame, page, reuseExisting: true);
        await page.StartNewEntryAsync();

        SetStatus("● Jurnal baru siap diisi.");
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