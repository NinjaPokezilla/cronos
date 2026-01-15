using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Cronos.Models;
using Cronos.Services;
using System.Collections.ObjectModel;

namespace Cronos.ViewModels;

public partial class TimelineViewModel : ObservableObject
{
    private readonly TimelineService _timelineService;
    private readonly int _campaignId;
    private bool _isPresentationMode;

    [ObservableProperty]
    private ObservableCollection<TimelineEvent> _events = new();

    [ObservableProperty]
    private ObservableCollection<EventConnection> _connections = new();

    [ObservableProperty]
    private TimelineEvent? _selectedEvent;

    [ObservableProperty]
    private string _newEventTitle = string.Empty;

    [ObservableProperty]
    private string _newEventDate = string.Empty;

    public TimelineViewModel(TimelineService timelineService, int campaignId)
    {
        _timelineService = timelineService;
        _campaignId = campaignId;
    }

    public async Task LoadAsync()
    {
        var events = await _timelineService.GetEventsAsync(_campaignId, !_isPresentationMode);
        Events = new ObservableCollection<TimelineEvent>(events);

        var connections = await _timelineService.GetConnectionsAsync(_campaignId);
        Connections = new ObservableCollection<EventConnection>(connections);
    }

    public void SetPresentationMode(bool isPresentation)
    {
        _isPresentationMode = isPresentation;
        _ = LoadAsync();
    }

    [RelayCommand]
    private async Task AddEventAsync()
    {
        if (string.IsNullOrWhiteSpace(NewEventTitle)) return;

        var order = Events.Count > 0 ? Events.Max(e => e.ChronologicalOrder) + 1 : 0;
        var evt = await _timelineService.CreateEventAsync(_campaignId, NewEventTitle, NewEventDate, order);
        Events.Add(evt);

        NewEventTitle = string.Empty;
        NewEventDate = string.Empty;
    }

    [RelayCommand]
    private async Task DeleteEventAsync(TimelineEvent? evt)
    {
        if (evt == null) return;
        await _timelineService.DeleteEventAsync(evt.Id);
        Events.Remove(evt);
    }

    [RelayCommand]
    private async Task SaveEventAsync()
    {
        if (SelectedEvent == null) return;
        await _timelineService.UpdateEventAsync(SelectedEvent);
    }

    [RelayCommand]
    private async Task CreateConnectionAsync(TimelineEvent? target)
    {
        if (SelectedEvent == null || target == null || SelectedEvent.Id == target.Id) return;

        var conn = await _timelineService.CreateConnectionAsync(SelectedEvent.Id, target.Id);
        Connections.Add(conn);
    }

    [RelayCommand]
    private async Task DeleteConnectionAsync(EventConnection? conn)
    {
        if (conn == null) return;
        await _timelineService.DeleteConnectionAsync(conn.Id);
        Connections.Remove(conn);
    }

    [RelayCommand]
    private void MoveEventUp()
    {
        if (SelectedEvent == null) return;
        var index = Events.IndexOf(SelectedEvent);
        if (index > 0)
        {
            Events.Move(index, index - 1);
            UpdateChronologicalOrder();
        }
    }

    [RelayCommand]
    private void MoveEventDown()
    {
        if (SelectedEvent == null) return;
        var index = Events.IndexOf(SelectedEvent);
        if (index < Events.Count - 1)
        {
            Events.Move(index, index + 1);
            UpdateChronologicalOrder();
        }
    }

    private async void UpdateChronologicalOrder()
    {
        for (int i = 0; i < Events.Count; i++)
        {
            Events[i].ChronologicalOrder = i;
            await _timelineService.UpdateEventAsync(Events[i]);
        }
    }
}
