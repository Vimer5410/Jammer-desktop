using System;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Jammer_desktop.ViewModels;
using Jammer.Core;

namespace Jammer_desktop.Views;

public partial class AddServerWindow : Window
{
    private readonly HomeView _homeView;
    public AddServerWindow(HomeView homeView)
    {
        InitializeComponent();
        _homeView = homeView;
    }

    private void CloseButton_OnClick(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    private async void AddServerButton_OnClick(object? sender, RoutedEventArgs e)
    {
        string directoryPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Jammer");
        Directory.CreateDirectory(directoryPath);
        string filePath = Path.Combine(directoryPath, "servers.json");

        if (JammerLink.IsValidLink(ServerlinkTextBox.Text))
        {
            try
            {
                await JammerLink.SaveLinkAsJson(new Uri(ServerlinkTextBox.Text), filePath);
                await JammerLink.SetLastConnectionLink(new Uri(ServerlinkTextBox.Text), filePath);
                
                if (DataContext is HomeViewModel viewModel)
                {
                    await viewModel.RefreshServersList(filePath);
                }
            
                Close();
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception);
                throw;
            }
        }
        else
        {
            InvalidLink_TextBlock.IsVisible = true;
        }
        
    }
    
    private void TitleDragArea_OnPointerPressed(object? sender, Avalonia.Input.PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            BeginMoveDrag(e);
    }

    private void PasteLinkButton_OnClick(object? sender, RoutedEventArgs e)
    {
        ServerlinkTextBox.Text = Clipboard?.TryGetTextAsync().Result;
    }

    private void ServerlinkTextBox_OnTextChanged(object? sender, TextChangedEventArgs e)
    {
        InvalidLink_TextBlock.IsVisible = false;
    }
}