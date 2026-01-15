using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Cronos.Models;
using Cronos.Services;
using System.Collections.ObjectModel;

namespace Cronos.ViewModels;

public partial class DecisionTreeViewModel : ObservableObject
{
    private readonly DecisionEngine _decisionEngine;
    private readonly NPCService _npcService;
    private readonly int _campaignId;

    [ObservableProperty]
    private ObservableCollection<DecisionNode> _nodes = new();

    [ObservableProperty]
    private ObservableCollection<NPC> _availableNPCs = new();

    [ObservableProperty]
    private DecisionNode? _selectedNode;

    [ObservableProperty]
    private DecisionChoice? _selectedChoice;

    [ObservableProperty]
    private string _newNodeTitle = string.Empty;

    [ObservableProperty]
    private string _newChoiceText = string.Empty;

    public DecisionTreeViewModel(DecisionEngine decisionEngine, NPCService npcService, int campaignId)
    {
        _decisionEngine = decisionEngine;
        _npcService = npcService;
        _campaignId = campaignId;
    }

    public async Task LoadAsync()
    {
        var nodes = await _decisionEngine.GetNodesAsync(_campaignId);
        Nodes = new ObservableCollection<DecisionNode>(nodes);

        var npcs = await _npcService.GetNPCsAsync(_campaignId);
        AvailableNPCs = new ObservableCollection<NPC>(npcs);

        // Avaliar requisitos
        await _decisionEngine.EvaluateAllRequirementsAsync(_campaignId);
    }

    [RelayCommand]
    private async Task AddNodeAsync()
    {
        if (string.IsNullOrWhiteSpace(NewNodeTitle)) return;

        int? parentChoiceId = SelectedChoice?.Id;
        var node = await _decisionEngine.CreateNodeAsync(_campaignId, NewNodeTitle, parentChoiceId);
        Nodes.Add(node);

        NewNodeTitle = string.Empty;
    }

    [RelayCommand]
    private async Task AddChoiceAsync()
    {
        if (SelectedNode == null || string.IsNullOrWhiteSpace(NewChoiceText)) return;

        var choice = await _decisionEngine.AddChoiceAsync(SelectedNode.Id, NewChoiceText);
        SelectedNode.Choices.Add(choice);
        OnPropertyChanged(nameof(SelectedNode));

        NewChoiceText = string.Empty;
    }

    [RelayCommand]
    private async Task DeleteNodeAsync(DecisionNode? node)
    {
        if (node == null) return;
        await _decisionEngine.DeleteNodeAsync(node.Id);
        Nodes.Remove(node);
    }

    [RelayCommand]
    private async Task DeleteChoiceAsync(DecisionChoice? choice)
    {
        if (choice == null) return;
        await _decisionEngine.DeleteChoiceAsync(choice.Id);
        SelectedNode?.Choices.Remove(choice);
        OnPropertyChanged(nameof(SelectedNode));
    }

    [RelayCommand]
    private async Task MakeChoiceAsync(DecisionChoice? choice)
    {
        if (choice == null || !choice.IsUnlocked) return;
        await _decisionEngine.MakeChoiceAsync(choice.Id);
        await LoadAsync(); // Recarregar para atualizar status
    }

    [RelayCommand]
    private async Task AddNPCRequirementAsync(NPC? npc)
    {
        if (SelectedChoice == null || npc == null) return;

        await _decisionEngine.AddRequirementAsync(
            SelectedChoice.Id,
            RequirementType.NPCPoints,
            npc.Id,
            50 // Valor padrão, pode ser editado depois
        );

        await LoadAsync();
    }

    [RelayCommand]
    private async Task AddNPCConsequenceAsync(NPC? npc)
    {
        if (SelectedChoice == null || npc == null) return;

        await _decisionEngine.AddConsequenceAsync(
            SelectedChoice.Id,
            ConsequenceType.NPCPointsChange,
            npc.Id,
            10 // Valor padrão
        );

        await LoadAsync();
    }

    [RelayCommand]
    private async Task SaveNodeAsync()
    {
        if (SelectedNode == null) return;
        await _decisionEngine.UpdateNodeAsync(SelectedNode);
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        await LoadAsync();
    }
}
