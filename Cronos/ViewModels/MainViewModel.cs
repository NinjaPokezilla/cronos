using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Cronos.Data;
using Cronos.Models;
using Cronos.Services;

namespace Cronos.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly CronosDbContext _context;
    private readonly CampaignService _campaignService;
    private readonly TimelineService _timelineService;
    private readonly NPCService _npcService;
    private readonly DecisionEngine _decisionEngine;
    private readonly SessionService _sessionService;

    [ObservableProperty]
    private Campaign? _campaign;

    [ObservableProperty]
    private string _currentView = "Timeline";

    [ObservableProperty]
    private bool _isPresentationMode;

    [ObservableProperty]
    private TimelineViewModel? _timelineViewModel;

    [ObservableProperty]
    private DecisionTreeViewModel? _decisionTreeViewModel;

    [ObservableProperty]
    private NPCViewModel? _npcViewModel;

    [ObservableProperty]
    private SessionViewModel? _sessionViewModel;

    public MainViewModel()
    {
        _context = new CronosDbContext();
        _campaignService = new CampaignService(_context);
        _timelineService = new TimelineService(_context);
        _npcService = new NPCService(_context);
        _decisionEngine = new DecisionEngine(_context);
        _sessionService = new SessionService(_context);
    }

    public async Task InitializeAsync()
    {
        // Criar banco de dados se não existir
        await _context.Database.EnsureCreatedAsync();
        
        // Carregar ou criar campanha
        Campaign = await _campaignService.GetOrCreateCampaignAsync();

        // Inicializar ViewModels
        TimelineViewModel = new TimelineViewModel(_timelineService, Campaign.Id);
        DecisionTreeViewModel = new DecisionTreeViewModel(_decisionEngine, _npcService, Campaign.Id);
        NpcViewModel = new NPCViewModel(_npcService, Campaign.Id);
        SessionViewModel = new SessionViewModel(_sessionService, _decisionEngine, Campaign.Id);

        // Carregar dados
        await TimelineViewModel.LoadAsync();
        await DecisionTreeViewModel.LoadAsync();
        await NpcViewModel.LoadAsync();
        await SessionViewModel.LoadAsync();
    }

    [RelayCommand]
    private void NavigateToTimeline() => CurrentView = "Timeline";

    [RelayCommand]
    private void NavigateToDecisions() => CurrentView = "Decisions";

    [RelayCommand]
    private void NavigateToNPCs() => CurrentView = "NPCs";

    [RelayCommand]
    private void NavigateToSession() => CurrentView = "Session";

    [RelayCommand]
    private void TogglePresentationMode()
    {
        IsPresentationMode = !IsPresentationMode;
        // Recarregar views com modo apresentação
        TimelineViewModel?.SetPresentationMode(IsPresentationMode);
    }

    public async Task SaveCampaignAsync()
    {
        if (Campaign != null)
        {
            await _campaignService.UpdateCampaignAsync(Campaign);
        }
    }
}
