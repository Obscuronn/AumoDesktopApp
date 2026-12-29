using System;
using AumoDesktop.Features.JournalEntry.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AumoDesktop.Features.JournalEntry.Controls.Models;

public sealed class AccountOption
{
    public AccountOption() { }

    public AccountOption(string id, string code, string name)
    {
        Id = id;
        Code = code;
        Name = name;
    }

    public string Id { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string DisplayLabel => $"{Code} - {Name}";
}

public partial class JournalLineRowItem : ObservableObject
{
    [ObservableProperty] public partial int RowNumber { get; set; }
    [ObservableProperty] public partial string AccountId { get; set; } = string.Empty;
    [ObservableProperty] public partial string? Description { get; set; }
    [ObservableProperty] public partial decimal Debit { get; set; }
    [ObservableProperty] public partial decimal Credit { get; set; }

    public double DebitValue
    {
        get => (double)Debit;
        set
        {
            var sanitized = double.IsNaN(value) || value < 0 ? 0m : Convert.ToDecimal(value);
            if (Debit != sanitized)
            {
                Debit = sanitized;
            }
        }
    }

    public double CreditValue
    {
        get => (double)Credit;
        set
        {
            var sanitized = double.IsNaN(value) || value < 0 ? 0m : Convert.ToDecimal(value);
            if (Credit != sanitized)
            {
                Credit = sanitized;
            }
        }
    }

    partial void OnDebitChanged(decimal value) => OnPropertyChanged(nameof(DebitValue));
    partial void OnCreditChanged(decimal value) => OnPropertyChanged(nameof(CreditValue));
}

public sealed record JournalLineUpdatedEventArgs(int Index, string Field, object? Value);