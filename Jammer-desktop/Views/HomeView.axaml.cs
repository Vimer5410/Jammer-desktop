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
    private static string _serverIp = "";

    private static int _serverPort = 7777;

    private static JammerClient _client = new JammerClient();

    private static ILogger _clientTcpLogger = Log.ForContext("SourceContext", "Client-Tcp");

    private static readonly string _jsonPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Jammer", "servers.json");

    private static bool _isConnected;
    
    private static ServerSettings _serverSettings = new ServerSettings();
    
    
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
        await RefreshServersList(_jsonPath);
    }
    
    public async Task RefreshServersList(string jsonPath)
    {
        _serverSettings = await JammerLink.GetServerSettigsFromJson(jsonPath);
        ServerComboBox.Items.Clear();
        var link = new ServerLink();
        for (int i = 0; i < _serverSettings.LinksList.Count; i++)
        {
            link = new ServerLink(){Link = _serverSettings.LinksList[i]};
            ServerComboBox.Items.Add(link);
            
            if (link.Link.AbsoluteUri == _serverSettings.LastConnectionLink?.AbsoluteUri)
            {
                ServerComboBox.SelectedItem = link;
            }
        }
    }
    //jammer://rbs@45.148.116.18:7777

    private async void ConnectButton_OnClick(object? sender, RoutedEventArgs e)
    {
        PulseRing();
        
        if (_isConnected)
        {
            RingHost.Classes.Remove("connected");
            _isConnected = false;
            await _client.DisconnectAsync();
            ConnectButton.IsEnabled = true;
            ConnectButton.Content = "Connect";
        }
        else
        {
            var homeviewmodel = (HomeViewModel)DataContext;
            homeviewmodel._logText = "";
            ChangeButtonToInactive();
        
            try
            {
                await JammerLink.SetLastConnectionLink(_serverSettings, _serverSettings.LinksList[ServerComboBox.SelectedIndex], _jsonPath);
            
                (_,_serverIp, _serverPort) = JammerLink.GetValuesFromLink(_serverSettings.LastConnectionLink);
                
                await _client.ConfigureClientAsync(_serverIp, _serverPort);
                _isConnected = true;
                Dispatcher.UIThread.Post(() =>
                {
                    ConnectButton.IsEnabled = true;
                    ConnectButton.Content = "Disconnect";
                    RingHost.Classes.Add("connected");
                });    
                await _client.DataTransfer();
            }
            catch (Exception ex)
            {
                _clientTcpLogger.Error("Ошибка: {Ex}", ex.Message);
                await _client.DisconnectAsync();
                _isConnected = false;
                ConnectButton.IsEnabled = true;
                ConnectButton.Content = "Connect";            
            }
        }
        
    }


    #region Методы центральной кнопки "Connect"

    private async void PulseRing()
    {
        RingGray.PlayBackRate = RingColor.PlayBackRate = 3;
        await Task.Delay(500);
        RingGray.PlayBackRate = RingColor.PlayBackRate = 1;
    }

    private void ChangeButtonToInactive()
    {
        ConnectButton.IsEnabled = false;
        ConnectButton.Content = "Connecting...";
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

    private async void DeleteServerButton_OnClick(object? sender, RoutedEventArgs e)
    {
        Uri jammerLink = (((Button)sender).DataContext as ServerLink).Link;
        await JammerLink.DeleteLinkFromJson(_serverSettings,  jammerLink, _jsonPath);
        await RefreshServersList(_jsonPath);
       
    }

    private async void ServerComboBox_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        Uri jammerLink = (ServerComboBox.SelectedItem as ServerLink)?.Link;
        await JammerLink.SetLastConnectionLink(_serverSettings, jammerLink, _jsonPath);
    }
}
