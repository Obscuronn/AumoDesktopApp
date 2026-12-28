using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using AumoDesktop.Features.JournalEntry.Controls;
using AumoDesktop.Features.JournalEntry.Models;
using AumoDesktop.Services.Api;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AumoDesktop.Features.JournalEntry.ViewModels;

public partial class JournalEntryFormViewModel
{
    public ObservableCollection<AccountOption> Accounts { get; } = [];

    [ObservableProperty]
    public partial bool IsLoadingAccounts { get; set; }

    [ObservableProperty]
    public partial string? AccountsError { get; set; }

    [RelayCommand]
    public async Task FetchAccountsAsync(CancellationToken cancellationToken = default)
    {
        IsLoadingAccounts = true;
        AccountsError = null;
        try
        {
            var response = await _apiService.GetAsync<List<AccountOption>>(
                "api/chart-of-accounts", cancellationToken);

            if (!response.IsSuccess)
            {
                AccountsError = !string.IsNullOrWhiteSpace(response.ErrorMessage)
                    ? response.ErrorMessage : "Gagal memuat akun";
                return;
            }

            Accounts.Clear();
            if (response.Data is null)
            {
                return;
            }

            foreach (var acc in response.Data)
            {
                Accounts.Add(new AccountOption(acc.Id, acc.Code, acc.Name));
            }
        }
        catch (OperationCanceledException) { }
        catch (Exception ex)
        {
            AccountsError = !string.IsNullOrWhiteSpace(ex.Message) ? ex.Message : "Gagal memuat akun";
        }
        finally { IsLoadingAccounts = false; }
    }
}