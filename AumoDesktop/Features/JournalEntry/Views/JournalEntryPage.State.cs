using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AumoDesktop.Features.JournalEntry.Views;

public sealed partial class JournalEntryPage
{
    private string? _entryId;
    private bool _isSubmitting;
    private string? _errorMessage;
    private string _entryStatus = "DRAFT";

    public event PropertyChangedEventHandler? PropertyChanged;

    public string? EntryId
    {
        get => _entryId;
        private set
        {
            if (SetField(ref _entryId, value))
            {
                OnPropertyChanged(nameof(IsEditMode));
            }
        }
    }

    public bool IsSubmitting
    {
        get => _isSubmitting;
        private set => SetField(ref _isSubmitting, value);
    }

    public string? ErrorMessage
    {
        get => _errorMessage;
        private set => SetField(ref _errorMessage, value);
    }

    public string EntryStatus
    {
        get => _entryStatus;
        private set
        {
            if (SetField(ref _entryStatus, value))
            {
                OnPropertyChanged(nameof(IsReadOnly));
            }
        }
    }

    public bool IsEditMode => !string.IsNullOrWhiteSpace(EntryId);

    public bool IsReadOnly => EntryStatus != "DRAFT";

    public bool HasLines => ViewModel.Lines.Count > 0;

    private bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}