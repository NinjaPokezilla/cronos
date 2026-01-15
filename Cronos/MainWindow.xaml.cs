using System.Windows;
using Cronos.ViewModels;

namespace Cronos;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;
    private bool _isPresentationMode;

    public MainWindow()
    {
        InitializeComponent();
        _viewModel = new MainViewModel();
        DataContext = _viewModel;
        
        Loaded += MainWindow_Loaded;
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        await _viewModel.InitializeAsync();
        
        if (_viewModel.Campaign != null)
        {
            TxtCampaignName.Text = _viewModel.Campaign.Name;
        }

        // Bind ViewModels to Views
        TimelineViewControl.DataContext = _viewModel.TimelineViewModel;
        DecisionViewControl.DataContext = _viewModel.DecisionTreeViewModel;
        NPCViewControl.DataContext = _viewModel.NpcViewModel;
        SessionViewControl.DataContext = _viewModel.SessionViewModel;
    }

    private void ShowView(string viewName)
    {
        TimelineViewControl.Visibility = viewName == "Timeline" ? Visibility.Visible : Visibility.Collapsed;
        DecisionViewControl.Visibility = viewName == "Decisions" ? Visibility.Visible : Visibility.Collapsed;
        NPCViewControl.Visibility = viewName == "NPCs" ? Visibility.Visible : Visibility.Collapsed;
        SessionViewControl.Visibility = viewName == "Session" ? Visibility.Visible : Visibility.Collapsed;
    }

    private void BtnTimeline_Click(object sender, RoutedEventArgs e) => ShowView("Timeline");
    private void BtnDecisions_Click(object sender, RoutedEventArgs e) => ShowView("Decisions");
    private void BtnNPCs_Click(object sender, RoutedEventArgs e) => ShowView("NPCs");
    private void BtnSession_Click(object sender, RoutedEventArgs e) => ShowView("Session");

    private void BtnPresentation_Click(object sender, RoutedEventArgs e)
    {
        _isPresentationMode = !_isPresentationMode;
        _viewModel.TogglePresentationModeCommand.Execute(null);
        
        BtnPresentation.Content = _isPresentationMode 
            ? "🔒  Modo Edição" 
            : "👁️  Modo Apresentação";
    }
}