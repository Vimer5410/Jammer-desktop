using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Jammer_desktop.ViewModels;

namespace Jammer_desktop.Views;

public partial class ServerManagementView : UserControl
{
    public ServerManagementView()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private async void OnLoaded(object? sender, RoutedEventArgs e)
    {
        if (DataContext is ServerManagementViewModel viewModel)
        {
            await viewModel.GetServersComboBoxItemsAsync();
        }
    }
}