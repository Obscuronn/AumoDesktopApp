using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using AumoDesktop.Features.JournalEntry.Controls;
using AumoDesktop.Features.JournalEntry.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AumoDesktop.Features.JournalEntry.ViewModels;

public partial class JournalEntryFormViewModel
{
    [ObservableProperty]
    public partial string TransactionDate { get; set; } = DateTime.Today.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);

    [ObservableProperty]
    public partial string ReferenceNumber { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Description { get; set; } = string.Empty;

    public ObservableCollection<JournalLineRowItem> Lines { get; } = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsBalanced))]
    public partial decimal TotalDebit { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsBalanced))]
    public partial decimal TotalCredit { get; set; }

    public bool IsBalanced => TotalDebit > 0m && TotalDebit == TotalCredit;

    [RelayCommand]
    public void AddLine() => Lines.Add(new JournalLineRowItem());

    [RelayCommand]
    public void RemoveLine(int index)
    {
        if (Lines.Count > 2 && index >= 0 && index < Lines.Count)
        {
            Lines.RemoveAt(index);
        }
    }

    public void UpdateLine(int index, string field, object? value)
    {
        if (index < 0 || index >= Lines.Count)
        {
            return;
        }

        var line = Lines[index];
        switch (field.ToLowerInvariant())
        {
            case "accountid": line.AccountId = value?.ToString() ?? string.Empty; break;
            case "debit": line.Debit = value is null ? 0m : Convert.ToDecimal(value, CultureInfo.InvariantCulture); break;
            case "credit": line.Credit = value is null ? 0m : Convert.ToDecimal(value, CultureInfo.InvariantCulture); break;
            case "memo":
            case "description": line.Description = value?.ToString(); break;
        }

        RecalculateTotals();
    }

    [RelayCommand]
    public void ResetForm()
    {
        TransactionDate = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        ReferenceNumber = string.Empty;
        Description = string.Empty;
        Entry = null;
        DetailError = null;
        InitializeLines(null);
    }

    private void InitializeLines(IEnumerable<JournalLineRowItem>? initialLines)
    {
        Lines.Clear();
        var items = initialLines?.ToList();
        if (items is { Count: > 0 })
        {
            foreach (var item in items)
            {
                Lines.Add(item);
            }
        }
        else
        {
            Lines.Add(new JournalLineRowItem());
            Lines.Add(new JournalLineRowItem());
        }
        RecalculateTotals();
    }

    private void Lines_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.OldItems is not null)
        {
            foreach (JournalLineRowItem item in e.OldItems)
            {
                item.PropertyChanged -= LineItem_PropertyChanged;
            }
        }
        if (e.NewItems is not null)
        {
            foreach (JournalLineRowItem item in e.NewItems)
            {
                item.PropertyChanged += LineItem_PropertyChanged;
            }
        }

        RecalculateTotals();
    }

    private void LineItem_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(JournalLineRowItem.Debit) or nameof(JournalLineRowItem.Credit))
        {
            RecalculateTotals();
        }
    }

    private void RecalculateTotals()
    {
        TotalDebit = Lines.Sum(l => l.Debit);
        TotalCredit = Lines.Sum(l => l.Credit);
    }
}