using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AumoDesktop.Features.JournalEntry.Controls;
using AumoDesktop.Features.JournalEntry.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AumoDesktop.Features.JournalEntry.ViewModels;

public partial class JournalEntryFormViewModel
{
    [ObservableProperty]
    public partial JournalEntryDetailDto? Entry { get; set; }

    [ObservableProperty]
    public partial bool IsLoadingDetail { get; set; }

    [ObservableProperty]
    public partial string? DetailError { get; set; }

    [RelayCommand]
    public async Task FetchDetailAsync(string? entryId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(entryId) || !int.TryParse(entryId, out var numericId))
        {
            return;
        }

        IsLoadingDetail = true;
        DetailError = null;
        try
        {
            var result = await _journalEntryService.GetByIdAsync(numericId, cancellationToken);
            Entry = result;

            if (result is null)
            {
                return;
            }

            TransactionDate = result.EntryDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            ReferenceNumber = result.TransactionNumber;
            Description = result.Description ?? string.Empty;

            var loadedLines = result.Lines.Select(l => new JournalLineRowItem
            {
                AccountId = l.AccountId.ToString(CultureInfo.InvariantCulture),
                Debit = l.Debit,
                Credit = l.Credit,
                Description = l.Description
            });

            InitializeLines(loadedLines);
        }
        catch (OperationCanceledException) { }
        catch (Exception ex)
        {
            DetailError = !string.IsNullOrWhiteSpace(ex.Message)
                ? ex.Message : "Gagal mengambil detail entri jurnal";
        }
        finally { IsLoadingDetail = false; }
    }
}