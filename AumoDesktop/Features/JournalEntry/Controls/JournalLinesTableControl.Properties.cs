using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;
using AumoDesktop.Features.JournalEntry.Controls.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using WinRT;

namespace AumoDesktop.Features.JournalEntry.Controls;

[GeneratedBindableCustomProperty]
public sealed partial class JournalLinesTableControl : UserControl
{
    public event RoutedEventHandler? AddLineClicked;
    public event EventHandler<int>? RemoveLineClicked;
    public event EventHandler<JournalLineUpdatedEventArgs>? LineUpdated;

    public static readonly DependencyProperty LinesProperty =
        DependencyProperty.Register(nameof(Lines), typeof(ObservableCollection<JournalLineRowItem>),
            typeof(JournalLinesTableControl), new PropertyMetadata(null, OnLinesPropertyChanged));

    public ObservableCollection<JournalLineRowItem> Lines
    {
        get => (ObservableCollection<JournalLineRowItem>)GetValue(LinesProperty);
        set => SetValue(LinesProperty, value);
    }

    public static readonly DependencyProperty AccountsProperty =
        DependencyProperty.Register(nameof(Accounts), typeof(IList<AccountOption>),
            typeof(JournalLinesTableControl), new PropertyMetadata(null));

    public IList<AccountOption> Accounts
    {
        get => (IList<AccountOption>)GetValue(AccountsProperty);
        set => SetValue(AccountsProperty, value);
    }

    public static readonly DependencyProperty IsReadOnlyProperty =
        DependencyProperty.Register(nameof(IsReadOnly), typeof(bool),
            typeof(JournalLinesTableControl), new PropertyMetadata(false, OnStateChanged));

    public bool IsReadOnly
    {
        get => (bool)GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    public static readonly DependencyProperty AddLineCommandProperty =
        DependencyProperty.Register(nameof(AddLineCommand), typeof(ICommand),
            typeof(JournalLinesTableControl), new PropertyMetadata(null));

    public ICommand? AddLineCommand
    {
        get => (ICommand?)GetValue(AddLineCommandProperty);
        set => SetValue(AddLineCommandProperty, value);
    }

    public static readonly DependencyProperty RemoveLineCommandProperty =
        DependencyProperty.Register(nameof(RemoveLineCommand), typeof(ICommand),
            typeof(JournalLinesTableControl), new PropertyMetadata(null));

    public ICommand? RemoveLineCommand
    {
        get => (ICommand?)GetValue(RemoveLineCommandProperty);
        set => SetValue(RemoveLineCommandProperty, value);
    }

    public bool IsEditable => !IsReadOnly;
    public bool HasLines => Lines is { Count: > 0 };
    public bool IsEmpty => !HasLines;
}