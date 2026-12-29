using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AumoDesktop.Features.JournalEntry.Controls;
using AumoDesktop.Features.JournalEntry.Models;
using AumoDesktop.Features.JournalEntry.Services;
using AumoDesktop.Services.Api;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AumoDesktop.Features.JournalEntry.ViewModels;

public partial class JournalEntryFormViewModel : ObservableObject
{
    private readonly ApiService _apiService;
    private readonly IJournalEntryService _journalEntryService;

    public JournalEntryFormViewModel(
        ApiService apiService,
        IJournalEntryService journalEntryService,
        IEnumerable<JournalLineRowItem>? initialLines = null)
    {
        _apiService = apiService ?? throw new ArgumentNullException(nameof(apiService));
        _journalEntryService = journalEntryService ?? throw new ArgumentNullException(nameof(journalEntryService));

        Lines.CollectionChanged += Lines_CollectionChanged;
        InitializeLines(initialLines);
    }

    public async Task InitializeAsync(string? entryId = null, CancellationToken cancellationToken = default)
    {
        await FetchAccountsAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(entryId))
        {
            await FetchDetailAsync(entryId, cancellationToken);
        }
    }
}