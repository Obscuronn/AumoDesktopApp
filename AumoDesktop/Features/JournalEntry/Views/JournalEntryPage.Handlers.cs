using System;
using AumoDesktop.Features.JournalEntry.Controls;
using AumoDesktop.Features.JournalEntry.Models;
using AumoDesktop.Services;
using Microsoft.UI.Xaml;

namespace AumoDesktop.Features.JournalEntry.Views;

public sealed partial class JournalEntryPage
{
    private void JournalLinesTable_LineUpdated(object? sender, JournalLineUpdatedEventArgs e)
    {
        Log.Debug("[{LogContext}] Line updated (Index={Index}, Field={Field})", LogContext, e.Index, e.Field);
        ViewModel.UpdateLine(e.Index, e.Field, e.Value);
    }

    private void FormActions_CancelClicked(object sender, RoutedEventArgs e)
    {
        Log.Information("[{LogContext}] Cancel clicked (EntryId={EntryId}, CanGoBack={CanGoBack})", LogContext, EntryId ?? "new", Frame.CanGoBack);
        if (Frame.CanGoBack)
        {
            Frame.GoBack();
        }
    }

    private async void FormActions_SubmitClicked(object sender, RoutedEventArgs e) =>
        await HandleSaveDraftAsync();

    private async void FormActions_DeleteClicked(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(EntryId) || !int.TryParse(EntryId, out var numericId))
        {
            Log.Warning("[{LogContext}] Delete ignored due to invalid EntryId={EntryId}", LogContext, EntryId);
            return;
        }

        IsSubmitting = true;
        ErrorMessage = null;
        Log.Information("[{LogContext}] Deleting journal entry (Id={EntryId})", LogContext, numericId);

        try
        {
            await _journalEntryService.DeleteAsync(numericId);
            Log.Information("[{LogContext}] Deleted journal entry (Id={EntryId})", LogContext, numericId);

            if (Frame.CanGoBack)
            {
                Frame.GoBack();
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = !string.IsNullOrWhiteSpace(ex.Message)
                ? ex.Message
                : "Gagal menghapus entri jurnal";
            Log.Error(ex, "[{LogContext}] Failed to delete journal entry (Id={EntryId})", LogContext, numericId);
            AppSentry.CaptureException(ex);
        }
        finally
        {
            IsSubmitting = false;
        }
    }
}