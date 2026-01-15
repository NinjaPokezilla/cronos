using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Cronos.Models;
using Cronos.ViewModels;

namespace Cronos.Views;

public partial class TimelineView : UserControl
{
    public TimelineView()
    {
        InitializeComponent();
    }

    private void EventCard_Click(object sender, MouseButtonEventArgs e)
    {
        if (sender is Border border && border.Tag is TimelineEvent evt && DataContext is TimelineViewModel vm)
        {
            vm.SelectedEvent = evt;
        }
    }
}
