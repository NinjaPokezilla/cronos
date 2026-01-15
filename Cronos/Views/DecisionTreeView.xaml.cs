using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Cronos.Models;
using Cronos.ViewModels;

namespace Cronos.Views;

public partial class DecisionTreeView : UserControl
{
    public DecisionTreeView()
    {
        InitializeComponent();
    }

    private void NodeCard_Click(object sender, MouseButtonEventArgs e)
    {
        if (sender is Border border && border.Tag is DecisionNode node && DataContext is DecisionTreeViewModel vm)
        {
            vm.SelectedNode = node;
            vm.SelectedChoice = null;
        }
    }

    private void ChoiceCard_Click(object sender, MouseButtonEventArgs e)
    {
        e.Handled = true; // Prevent bubble to node
        if (sender is Border border && border.Tag is DecisionChoice choice && DataContext is DecisionTreeViewModel vm)
        {
            vm.SelectedChoice = choice;
        }
    }
}
