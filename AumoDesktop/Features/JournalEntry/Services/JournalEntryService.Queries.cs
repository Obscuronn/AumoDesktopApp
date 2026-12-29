using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AumoDesktop.Features.JournalEntry.Models;

namespace AumoDesktop.Features.JournalEntry.Services;

public partial class JournalEntryService
{
    public async Task<List<string>> SearchDescriptionsAsync(
        SearchDescriptionsParams? parameters = null,
        CancellationToken cancellationToken = default)
    {
        var query = string.IsNullOrWhiteSpace(parameters?.Q)
            ? string.Empty
            : $"?Q={Uri.EscapeDataString(parameters.Q)}";

        var response = await _apiService.GetAsync<List<string>>(
            $"api/v1/journal-entry/search-descriptions{query}",
            cancellationToken);

        EnsureSuccess(response);
        return response.Data ?? [];
    }

    public async Task<string> GetNextTransactionNumberAsync(
        NextTransactionNumberParams? parameters = null,
        CancellationToken cancellationToken = default)
    {
        var queryParams = new List<string>();
        if (!string.IsNullOrWhiteSpace(parameters?.JournalType))
        {
            queryParams.Add($"JournalType={Uri.EscapeDataString(parameters.JournalType)}");
        }

        if (!string.IsNullOrWhiteSpace(parameters?.EntryDate))
        {
            queryParams.Add($"EntryDate={Uri.EscapeDataString(parameters.EntryDate)}");
        }

        var queryString = queryParams.Count > 0 ? "?" + string.Join("&", queryParams) : string.Empty;

        var response = await _apiService.GetAsync<string>(
            $"api/v1/journal-entry/next-transaction-number{queryString}",
            cancellationToken);

        EnsureSuccess(response);
        return response.Data ?? string.Empty;
    }
}