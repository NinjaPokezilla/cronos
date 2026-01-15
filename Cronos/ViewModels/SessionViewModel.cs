using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Cronos.Models;
using Cronos.Services;
using System.Collections.ObjectModel;

namespace Cronos.ViewModels;

public partial class SessionViewModel : ObservableObject
{
    private readonly SessionService _sessionService;
    private readonly DecisionEngine _decisionEngine;
    private readonly int _campaignId;

    [ObservableProperty]
    private ObservableCollection<SessionNote> _sessionNotes = new();

    [ObservableProperty]
    private ObservableCollection<DecisionChoice> _choicesMade = new();

    [ObservableProperty]
    private SessionNote? _currentSession;

    [ObservableProperty]
    private string _noteContent = string.Empty;

    public SessionViewModel(SessionService sessionService, DecisionEngine decisionEngine, int campaignId)
    {
        _sessionService = sessionService;
        _decisionEngine = decisionEngine;
        _campaignId = campaignId;
    }

    public async Task LoadAsync()
    {
        var notes = await _sessionService.GetSessionNotesAsync(_campaignId);
        SessionNotes = new ObservableCollection<SessionNote>(notes);

        var choices = await _sessionService.GetChoicesMadeAsync(_campaignId);
        ChoicesMade = new ObservableCollection<DecisionChoice>(choices);

        CurrentSession = await _sessionService.GetCurrentSessionAsync(_campaignId);
        if (CurrentSession != null)
        {
            NoteContent = CurrentSession.Content;
        }
    }

    [RelayCommand]
    private async Task StartNewSessionAsync()
    {
        var sessionNumber = await _sessionService.GetNextSessionNumberAsync(_campaignId);
        CurrentSession = await _sessionService.CreateSessionNoteAsync(_campaignId, sessionNumber);
        SessionNotes.Insert(0, CurrentSession);
        NoteContent = string.Empty;
    }

    [RelayCommand]
    private async Task SaveNotesAsync()
    {
        if (CurrentSession == null) return;
        CurrentSession.Content = NoteContent;
        await _sessionService.UpdateSessionNoteAsync(CurrentSession);
    }

    [RelayCommand]
    private async Task DeleteSessionAsync(SessionNote? note)
    {
        if (note == null) return;
        await _sessionService.DeleteSessionNoteAsync(note.Id);
        SessionNotes.Remove(note);

        if (CurrentSession?.Id == note.Id)
        {
            CurrentSession = SessionNotes.FirstOrDefault();
            NoteContent = CurrentSession?.Content ?? string.Empty;
        }
    }

    [RelayCommand]
    private void SelectSession(SessionNote? note)
    {
        if (note == null) return;
        CurrentSession = note;
        NoteContent = note.Content;
    }

    [RelayCommand]
    private async Task RefreshChoicesAsync()
    {
        var choices = await _sessionService.GetChoicesMadeAsync(_campaignId);
        ChoicesMade = new ObservableCollection<DecisionChoice>(choices);
    }
}
