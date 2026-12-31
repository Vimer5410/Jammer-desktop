using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using Jammer_desktop.Views;
using Jammer.Core;
using Serilog;

namespace Jammer_desktop.ViewModels;

public partial class HomeViewModel : ViewModelBase
{
    [ObservableProperty]
    private static string _serverIp = "";

    [ObservableProperty]
    private static int _serverPort = 7777;

    [ObservableProperty]
    private static JammerClient _client = new JammerClient();

    [ObservableProperty]
    private static ILogger _clientTcpLogger = Log.ForContext("SourceContext", "Client-Tcp");
    
    
    private static readonly string _jsonPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Jammer", "servers.json");

    [ObservableProperty]
    private static bool _isConnected;
    
    [ObservableProperty]
    private static string _connectButtonText = "Connect";
    
    [ObservableProperty]
    private static bool _connectButtonEnable =  true;
    
    [ObservableProperty]
    private static bool _isRingHostConnect;

    [ObservableProperty] 
    private static int _serverComboBoxSelectedIndex = 1;

    [ObservableProperty] 
    private static ServerLink _serverComboBoxSelectedItem;
    
    public ObservableCollection<ServerLink> ServerComboBoxItems { get; } = new();
    
    [ObservableProperty]
    private static ServerSettings _serverSettings = new ServerSettings();
    
    
    [ObservableProperty]
    public string _logText = "Консольный вывод...";

    public HomeViewModel()
    {
        GuiLogSink.OnLog += (source, line) =>
        {
            if (source != "SshService")
                LogText += line;
        };
    }
    
    
    public async Task ConnectToServer()
    {
        
        if (_isConnected)
        {
            IsRingHostConnect = false;
            _isConnected = false;
            await _client.DisconnectAsync();
            ConnectButtonEnable = true;
            ConnectButtonText = "Connect";
        }
        else
        {
            LogText = "";
            ChangeButtonToInactive();
        
            try
            {
                await JammerLink.SetLastConnectionLink(_serverSettings, _serverSettings.LinksList[_serverComboBoxSelectedIndex], _jsonPath);
            
                (_,_serverIp, _serverPort) = JammerLink.GetValuesFromLink(_serverSettings.LastConnectionLink);
                
                await _client.ConfigureClientAsync(_serverIp, _serverPort);
                _isConnected = true;
                Dispatcher.UIThread.Post(() =>
                {
                    ConnectButtonEnable = true;
                    ConnectButtonText = "Disconnect";
                    IsRingHostConnect = true;  
                });    
                await _client.DataTransfer();
            }
            catch (Exception ex)
            {
                _clientTcpLogger.Error("Ошибка: {Ex}", ex.Message);
                await _client.DisconnectAsync();
                _isConnected = false;
                ConnectButtonEnable = true;
                ConnectButtonText = "Connect";            
            }
        }
        
    }
    
    public async Task RefreshServersList(string jsonPath)
    {
        _serverSettings = await JammerLink.GetServerSettigsFromJson(jsonPath);
        ServerComboBoxItems.Clear();
        var link = new ServerLink();
        for (int i = 0; i < _serverSettings.LinksList.Count; i++)
        {
            link = new ServerLink(){Link = _serverSettings.LinksList[i]};
            ServerComboBoxItems.Add(link);
            
            if (link.Link.AbsoluteUri == _serverSettings.LastConnectionLink?.AbsoluteUri)
            {
                ServerComboBoxSelectedItem = link;
            }
        }
    }
    
    
    public async void DeleteServerButton(object? sender)
    {
        Uri jammerLink = (((Button)sender).DataContext as ServerLink).Link;
        await JammerLink.DeleteLinkFromJson(_serverSettings,  jammerLink, _jsonPath);
        await RefreshServersList(_jsonPath);
       
    }
    
    public async void ServerComboBoxSelectionChange()
    {
        Uri jammerLink = (_serverComboBoxSelectedItem as ServerLink)?.Link;
        if (jammerLink==null)
        {
            return;
        }
        await JammerLink.SetLastConnectionLink(_serverSettings, jammerLink, _jsonPath);
    }
    
    
    private void ChangeButtonToInactive()
    {
        ConnectButtonEnable = false;
        ConnectButtonText = "Connecting...";
    }
}