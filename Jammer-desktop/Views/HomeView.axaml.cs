using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Threading;
using Jammer_desktop.ViewModels;
using Jammer.Core;
using Jammer.Core.Routing;
using Jammer.Core.Tun;
using Org.BouncyCastle.Asn1.TeleTrust;
using Serilog;

namespace Jammer_desktop.Views;


public class ServerLink
{
    public Uri Link { get; set; }
}

public partial class HomeView : UserControl
{

    private static JammerClient _client = new JammerClient();

    private static ILogger _clientTcpLogger = Log.ForContext("SourceContext", "Client-Tcp");

    private static readonly string _jsonPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Jammer", "servers.json");
    
    
    static HomeView()
    {
        AppDomain.CurrentDomain.UnhandledException += async (sender, eventArgs) =>
        {
            await _client.DisconnectAsync();
        };

        //закрытие окна
        AppDomain.CurrentDomain.ProcessExit += async (sender, eventArgs) =>
        {
            await _client.DisconnectAsync();
        };
    }
    
    public HomeView()
    {
        InitializeComponent();
        Loaded += HomeView_OnLoad;

        // консоль сама прокручивается к последней строке
        GuiLogSink.OnLog += (_, _) =>
            Dispatcher.UIThread.Post(() => LogScrollViewer.ScrollToEnd(), DispatcherPriority.Background);
    }

    private async void HomeView_OnLoad(object? sender, RoutedEventArgs e)
    {
        if (DataContext is HomeViewModel viewModel)
        {
            await viewModel.RefreshServersList(_jsonPath);
        }
        
    }
    
    
    private async void ServerComboBox_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (DataContext is HomeViewModel homeviewModel)
        {
            homeviewModel.ServerComboBoxSelectionChange();
        }
    }
    
    private async void DeleteServerButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is HomeViewModel homeviewModel)
        {
            homeviewModel.DeleteServerButton(sender);
        }
       
    }
    
    //jammer://rbs@45.148.116.18:7777

    private async void ConnectButton_OnClick(object? sender, RoutedEventArgs e)
    {
        PulseRing();
        
        if (DataContext is HomeViewModel viewModel)
        {
            await viewModel.ConnectToServer();
        }
    }


    #region Методы центральной кнопки "Connect"

    private async void PulseRing()
    {
        RingGray.PlayBackRate = RingColor.PlayBackRate = 3;
        await Task.Delay(500);
        RingGray.PlayBackRate = RingColor.PlayBackRate = 1;
    }
    
    
    private void LogHeader_OnPointerPressed(object? sender, Avalonia.Input.PointerPressedEventArgs e)
    {
        LogBody.IsVisible = !LogBody.IsVisible;

        if (LogBody.IsVisible) LogCard.Classes.Add("open");
        else LogCard.Classes.Remove("open");
    }

    #endregion

    private void AddServerButton_OnClick(object? sender, RoutedEventArgs e)
    {
        var addServerWindow = new AddServerWindow(this);
        addServerWindow.Show((Window)TopLevel.GetTopLevel(this)!);
    }
    
}
