using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AumoDesktop.Features.JournalEntry.Models;

namespace AumoDesktop.Features.JournalEntry.Services;

public interface IJournalEntryService
{
    Task<JournalEntryDetailDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<JournalEntryDetailDto?> CreateAsync(CreateJournalEntryRequest body, CancellationToken cancellationToken = default);
    Task<JournalEntryDetailDto?> EditAsync(int id, UpdateJournalEntryRequest body, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<List<string>> SearchDescriptionsAsync(SearchDescriptionsParams? parameters = null, CancellationToken cancellationToken = default);
    Task<string> GetNextTransactionNumberAsync(NextTransactionNumberParams? parameters = null, CancellationToken cancellationToken = default);
}