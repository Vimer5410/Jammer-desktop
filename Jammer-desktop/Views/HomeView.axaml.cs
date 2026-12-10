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

public partial class HomeView : UserControl
{
    private static string _serverIp = "";

    private static int _serverPort = 7777;

    private static JammerClient client = new JammerClient();

    private static ILogger _clientTcpLogger = Log.ForContext("SourceContext", "Client-Tcp");

    private static readonly string jsonPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Jammer", "servers.json");

    private static bool isConnected;
    private static List<Uri> links = new List<Uri>();
    
    
    static HomeView()
    {
        AppDomain.CurrentDomain.UnhandledException += async (sender, eventArgs) =>
        {
            await client.DisconnectAsync();
        };

        //закрытие окна
        AppDomain.CurrentDomain.ProcessExit += async (sender, eventArgs) =>
        {
            await client.DisconnectAsync();
        };
    }
    
    public HomeView()
    {
        InitializeComponent();
        Loaded += HomeView_OnLoad;
        ServerComboBox.SelectedIndex = 0;

        // консоль сама прокручивается к последней строке
        GuiLogSink.OnLog += (_, _) =>
            Dispatcher.UIThread.Post(() => LogScrollViewer.ScrollToEnd(), DispatcherPriority.Background);
    }

    private async void HomeView_OnLoad(object? sender, RoutedEventArgs e)
    {
        await RefreshServersList(jsonPath);
    }
    
    public async Task RefreshServersList(string jsonPath)
    {
        links = await JammerLink.GetLinkFromJson(jsonPath);
        ServerComboBox.Items.Clear();
        for (int i = 0; i < links.Count; i++)
        {
            ServerComboBox.Items.Add(links[i].UserInfo);
        }
    }

    private async void ConnectButton_OnClick(object? sender, RoutedEventArgs e)
    {
        PulseRing();

        if (isConnected)
        {
            RingHost.Classes.Remove("connected");
            isConnected = false;
            await client.DisconnectAsync();
            ConnectButton.IsEnabled = true;
            ConnectButton.Content = "Connect";
        }
        else
        {
            _serverIp = (string)ServerComboBox.SelectedItem;
            File.WriteAllText(jsonPath, _serverIp);
        
            var homeviewmodel = (HomeViewModel)DataContext;
            homeviewmodel._logText = "";
            ChangeButtonToInactive();
        
            try
            {
                await client.ConfigureClientAsync(_serverIp, _serverPort);
                isConnected = true;
                Dispatcher.UIThread.Post(() =>
                {
                    ConnectButton.IsEnabled = true;
                    ConnectButton.Content = "Disconnect";
                    RingHost.Classes.Add("connected");
                });    
                await client.DataTransfer();
            }
            catch (Exception ex)
            {
                _clientTcpLogger.Error("Ошибка: {Ex}", ex.Message);
                await client.DisconnectAsync();
                isConnected = false;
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
        addServerWindow.Show();
    }
}
