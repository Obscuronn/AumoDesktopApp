using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using AumoDesktop.Features.JournalEntry.Controls.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AumoDesktop.Features.JournalEntry.Controls;

public sealed partial class JournalLinesTableControl
{
    public JournalLinesTableControl()
    {
        InitializeComponent();
        Lines = new ObservableCollection<JournalLineRowItem>();
        Accounts = Array.Empty<AccountOption>();
    }

    private static void OnStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is JournalLinesTableControl control)
        {
            control.Bindings.Update();
        }
    }

    private static void OnLinesPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not JournalLinesTableControl control)
        {
            return;
        }

        if (e.OldValue is ObservableCollection<JournalLineRowItem> oldCol)
        {
            oldCol.CollectionChanged -= control.Lines_CollectionChanged;
        }

        if (e.NewValue is ObservableCollection<JournalLineRowItem> newCol)
        {
            newCol.CollectionChanged += control.Lines_CollectionChanged;
            control.RefreshRowNumbers();
        }

        control.Bindings.Update();
    }

    private void Lines_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        RefreshRowNumbers();
        Bindings.Update();
    }

    private void RefreshRowNumbers()
    {
        if (Lines is null)
        {
            return;
        }

        for (int i = 0; i < Lines.Count; i++)
        {
            Lines[i].RowNumber = i + 1;
        }
    }

    private void AddLineButton_Click(object sender, RoutedEventArgs e)
    {
        AddLineClicked?.Invoke(this, e);
        if (AddLineCommand?.CanExecute(null) == true)
        {
            AddLineCommand.Execute(null);
        }
    }

    private void RemoveLineButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: JournalLineRowItem item } && Lines is not null)
        {
            var index = Lines.IndexOf(item);
            if (index < 0)
            {
                return;
            }

            RemoveLineClicked?.Invoke(this, index);
            if (RemoveLineCommand?.CanExecute(index) == true)
            {
                RemoveLineCommand.Execute(index);
            }
        }
    }

    private void AccountComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        => RaiseLineUpdated(sender, "accountId", (sender as ComboBox)?.DataContext is JournalLineRowItem item ? item.AccountId : null);

    private void DebitNumberBox_ValueChanged(NumberBox sender, NumberBoxValueChangedEventArgs args)
        => RaiseLineUpdated(sender, "debit", sender.DataContext is JournalLineRowItem item ? item.Debit : null);

    private void CreditNumberBox_ValueChanged(NumberBox sender, NumberBoxValueChangedEventArgs args)
        => RaiseLineUpdated(sender, "credit", sender.DataContext is JournalLineRowItem item ? item.Credit : null);

    private void RaiseLineUpdated(object sender, string field, object? value)
    {
        if (sender is FrameworkElement { DataContext: JournalLineRowItem item } && Lines is not null)
        {
            var index = Lines.IndexOf(item);
            if (index >= 0)
            {
                LineUpdated?.Invoke(this, new JournalLineUpdatedEventArgs(index, field, value));
            }
        }
    }
}