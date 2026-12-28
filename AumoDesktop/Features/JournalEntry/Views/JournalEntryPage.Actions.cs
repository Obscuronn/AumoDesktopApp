using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using AumoDesktop.Features.JournalEntry.Models;
using AumoDesktop.Services;
using Sentry;

namespace AumoDesktop.Features.JournalEntry.Views;

public sealed partial class JournalEntryPage
{
    public async Task HandleSaveDraftAsync()
    {
        IsSubmitting = true;
        ErrorMessage = null;
        var numericId = 0;
        var isUpdate = !string.IsNullOrWhiteSpace(EntryId) && int.TryParse(EntryId, out numericId);
        Log.Information(
            "[{LogContext}] Saving journal draft (Mode={Mode}, EntryId={EntryId}, LineCount={LineCount})",
            LogContext, isUpdate ? "Edit" : "Create", EntryId ?? "new", ViewModel.Lines.Count);

        try
        {
            var entryDate = ParseEntryDate();
            var lineDtos = BuildLineDtos();

            if (isUpdate)
            {
                var updatePayload = new UpdateJournalEntryRequest(
                    ViewModel.ReferenceNumber, "GENERAL", entryDate, ViewModel.Description, lineDtos);
                await _journalEntryService.EditAsync(numericId, updatePayload);
                await ViewModel.FetchDetailAsync(EntryId!);
                Log.Information("[{LogContext}] Updated journal draft (Id={EntryId})", LogContext, numericId);
            }
            else
            {
                var createPayload = new CreateJournalEntryRequest(
                    ViewModel.ReferenceNumber, "GENERAL", entryDate, ViewModel.Description, lineDtos);
                var created = await _journalEntryService.CreateAsync(createPayload);
                if (created is not null)
                {
                    EntryId = created.Id.ToString(CultureInfo.InvariantCulture);
                    await ViewModel.FetchDetailAsync(EntryId);
                    Log.Information("[{LogContext}] Created journal draft (Id={EntryId})", LogContext, EntryId);
                }
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = !string.IsNullOrWhiteSpace(ex.Message) ? ex.Message : "Gagal menyimpan draf jurnal";
            Log.Error(ex, "[{LogContext}] Failed to save journal draft (EntryId={EntryId})", LogContext, EntryId ?? "new");
            AppSentry.CaptureException(ex);
        }
        finally { IsSubmitting = false; }
    }

    public async Task HandlePostAsync()
    {
        if (!ViewModel.IsBalanced)
        {
            Log.Warning("[{LogContext}] Post skipped because journal is not balanced (EntryId={EntryId})", LogContext, EntryId ?? "new");
            AppSentry.CaptureMessage("JournalEntryPage post skipped: unbalanced lines", SentryLevel.Warning);
            return;
        }

        IsSubmitting = true;
        ErrorMessage = null;
        Log.Information("[{LogContext}] Posting journal entry (EntryId={EntryId})", LogContext, EntryId ?? "new");

        try
        {
            if (string.IsNullOrWhiteSpace(EntryId))
            {
                await HandleSaveDraftAsync();
            }

            if (!string.IsNullOrWhiteSpace(EntryId))
            {
                await ViewModel.FetchDetailAsync(EntryId);
                EntryStatus = "POSTED";
                Log.Information("[{LogContext}] Posted journal entry (EntryId={EntryId})", LogContext, EntryId);
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = !string.IsNullOrWhiteSpace(ex.Message) ? ex.Message : "Gagal melakukan posting jurnal";
            Log.Error(ex, "[{LogContext}] Failed to post journal entry (EntryId={EntryId})", LogContext, EntryId ?? "new");
            AppSentry.CaptureException(ex);
        }
        finally { IsSubmitting = false; }
    }

    private DateTime ParseEntryDate() =>
        DateTime.TryParseExact(
            ViewModel.TransactionDate, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed)
            ? parsed
            : DateTime.Today;

    private List<JournalEntryLineDto> BuildLineDtos() =>
        ViewModel.Lines.Select(l => new JournalEntryLineDto(
            AccountId: int.TryParse(l.AccountId, out var accId) ? accId : 0,
            Description: l.Description,
            Debit: l.Debit,
            Credit: l.Credit
        )).ToList();
}