using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Cronos.Models;
using Cronos.Services;
using System.Collections.ObjectModel;

namespace Cronos.ViewModels;

public partial class NPCViewModel : ObservableObject
{
    private readonly NPCService _npcService;
    private readonly int _campaignId;

    [ObservableProperty]
    private ObservableCollection<NPC> _npcs = new();

    [ObservableProperty]
    private NPC? _selectedNPC;

    [ObservableProperty]
    private string _newNPCName = string.Empty;

    [ObservableProperty]
    private int _pointsToAdd = 10;

    public NPCViewModel(NPCService npcService, int campaignId)
    {
        _npcService = npcService;
        _campaignId = campaignId;
    }

    public async Task LoadAsync()
    {
        var npcs = await _npcService.GetNPCsAsync(_campaignId);
        Npcs = new ObservableCollection<NPC>(npcs);
    }

    [RelayCommand]
    private async Task AddNPCAsync()
    {
        if (string.IsNullOrWhiteSpace(NewNPCName)) return;

        var npc = await _npcService.CreateNPCAsync(_campaignId, NewNPCName);
        Npcs.Add(npc);
        NewNPCName = string.Empty;
    }

    [RelayCommand]
    private async Task DeleteNPCAsync(NPC? npc)
    {
        if (npc == null) return;
        await _npcService.DeleteNPCAsync(npc.Id);
        Npcs.Remove(npc);
    }

    [RelayCommand]
    private async Task SaveNPCAsync()
    {
        if (SelectedNPC == null) return;
        await _npcService.UpdateNPCAsync(SelectedNPC);
    }

    [RelayCommand]
    private async Task AddPointsAsync()
    {
        if (SelectedNPC == null) return;
        await _npcService.AddPointsAsync(SelectedNPC.Id, PointsToAdd);
        SelectedNPC.RelationshipPoints += PointsToAdd;
        OnPropertyChanged(nameof(SelectedNPC));
    }

    [RelayCommand]
    private async Task RemovePointsAsync()
    {
        if (SelectedNPC == null) return;
        await _npcService.AddPointsAsync(SelectedNPC.Id, -PointsToAdd);
        SelectedNPC.RelationshipPoints -= PointsToAdd;
        OnPropertyChanged(nameof(SelectedNPC));
    }

    [RelayCommand]
    private async Task ResetPointsAsync()
    {
        if (SelectedNPC == null) return;
        await _npcService.SetPointsAsync(SelectedNPC.Id, 0);
        SelectedNPC.RelationshipPoints = 0;
        OnPropertyChanged(nameof(SelectedNPC));
    }
}
