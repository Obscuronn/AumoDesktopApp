using System;
using System.Threading;
using System.Threading.Tasks;
using AumoDesktop.Features.JournalEntry.Messages;
using AumoDesktop.Features.JournalEntry.Models;
using AumoDesktop.Services;
using AumoDesktop.Services.Api;
using CommunityToolkit.Mvvm.Messaging;

namespace AumoDesktop.Features.JournalEntry.Services;

public partial class JournalEntryService : IJournalEntryService
{
    private readonly ApiService _apiService;
    private readonly IMessenger _messenger;

    public JournalEntryService(ApiService apiService, IMessenger? messenger = null)
    {
        ArgumentNullException.ThrowIfNull(apiService);
        _apiService = apiService;
        _messenger = messenger ?? WeakReferenceMessenger.Default;
    }

    public async Task<JournalEntryDetailDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _apiService.GetAsync<JournalEntryDetailDto>(
            $"api/v1/journal-entry/{id}",
            cancellationToken);

        EnsureSuccess(response);
        return response.Data;
    }

    public async Task<JournalEntryDetailDto?> CreateAsync(CreateJournalEntryRequest body, CancellationToken cancellationToken = default)
    {
        var response = await _apiService.PostAsync<CreateJournalEntryRequest, JournalEntryDetailDto>(
            "api/v1/journal-entry/create",
            body,
            cancellationToken);

        EnsureSuccess(response);

        // Invalidate cache / beritahu halaman Reports & Dashboard
        _messenger.Send(new JournalEntryChangedMessage(response.Data?.Id));
        return response.Data;
    }

    public async Task<JournalEntryDetailDto?> EditAsync(int id, UpdateJournalEntryRequest body, CancellationToken cancellationToken = default)
    {
        var response = await _apiService.PutAsync<UpdateJournalEntryRequest, JournalEntryDetailDto>(
            $"api/v1/journal-entry/edit/{id}",
            body,
            cancellationToken);

        EnsureSuccess(response);

        // Invalidate cache / beritahu halaman Reports & Dashboard
        _messenger.Send(new JournalEntryChangedMessage(id));
        return response.Data;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _apiService.DeleteAsync(
            $"api/v1/journal-entry/delete/{id}",
            cancellationToken);

        EnsureSuccess(response);

        // Invalidate cache / beritahu halaman Reports & Dashboard
        _messenger.Send(new JournalEntryChangedMessage(id));
    }

    private static void EnsureSuccess<T>(ApiResponse<T> response)
    {
        if (!response.IsSuccess)
        {
            throw new InvalidOperationException(
                response.ErrorMessage ?? "Terjadi kesalahan saat memproses jurnal.");
        }
    }
}