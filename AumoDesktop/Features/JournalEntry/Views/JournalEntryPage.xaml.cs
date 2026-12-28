using System.Collections.Specialized;
using System.ComponentModel;
using System.Threading.Tasks;
using AumoDesktop.Features.JournalEntry.Services;
using AumoDesktop.Features.JournalEntry.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Serilog;

namespace AumoDesktop.Features.JournalEntry.Views;

public sealed partial class JournalEntryPage : Page, INotifyPropertyChanged
{
    private const string LogContext = "JournalEntryPage";
    private static readonly ILogger Log = Serilog.Log.ForContext<JournalEntryPage>();

    private readonly IJournalEntryService _journalEntryService;

    public JournalEntryFormViewModel ViewModel { get; }

    public JournalEntryPage()
    {
        Log.Debug("[{LogContext}] Initializing JournalEntryPage", LogContext);
        InitializeComponent();

        _journalEntryService = App.Current.Services.GetRequiredService<IJournalEntryService>();
        ViewModel = App.Current.Services.GetRequiredService<JournalEntryFormViewModel>();

        ViewModel.PropertyChanged += ViewModel_PropertyChanged;
        ViewModel.Lines.CollectionChanged += Lines_CollectionChanged;
    }

    public async Task StartNewEntryAsync()
    {
        Log.Information("[{LogContext}] Starting new journal entry", LogContext);
        EntryId = null;
        EntryStatus = "DRAFT";
        ErrorMessage = null;
        IsSubmitting = false;

        await ViewModel.InitializeAsync(entryId: null);
        ErrorMessage = ViewModel.DetailError ?? ViewModel.AccountsError;

        if (!string.IsNullOrWhiteSpace(ErrorMessage))
        {
            Log.Warning("[{LogContext}] StartNewEntryAsync finished with error: {ErrorMessage}", LogContext, ErrorMessage);
        }
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        EntryId = e.Parameter?.ToString();
        Log.Information("[{LogContext}] Navigated to JournalEntryPage (EntryId={EntryId})", LogContext, EntryId ?? "new");

        await ViewModel.InitializeAsync(EntryId);
        ErrorMessage = ViewModel.DetailError ?? ViewModel.AccountsError;

        if (!string.IsNullOrWhiteSpace(ErrorMessage))
        {
            Log.Warning(
                "[{LogContext}] Initial load reported error (EntryId={EntryId}, DetailError={DetailError}, AccountsError={AccountsError})",
                LogContext,
                EntryId ?? "new",
                ViewModel.DetailError,
                ViewModel.AccountsError);
        }
    }

    private void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(JournalEntryFormViewModel.Entry) && ViewModel.Entry is not null)
        {
            EntryStatus = "DRAFT";
        }
    }

    private void Lines_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) =>
        OnPropertyChanged(nameof(HasLines));
}