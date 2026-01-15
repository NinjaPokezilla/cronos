using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Cronos.Models;
using Cronos.ViewModels;

namespace Cronos.Views;

public partial class NPCView : UserControl
{
    public NPCView()
    {
        InitializeComponent();
    }

    private void NPCCard_Click(object sender, MouseButtonEventArgs e)
    {
        if (sender is Border border && border.Tag is NPC npc && DataContext is NPCViewModel vm)
        {
            vm.SelectedNPC = npc;
        }
    }
}
