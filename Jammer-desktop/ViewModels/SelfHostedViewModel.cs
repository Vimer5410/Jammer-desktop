using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Jammer.Deploy;
using Serilog;

namespace Jammer_desktop.ViewModels;

public partial class SelfHostedViewModel : ViewModelBase
{
    
    private static readonly string _jsonPath = 
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Jammer", "selfhosted-servers.json");
    
    [ObservableProperty]
    private string logText = "Здесь появятся логи установки...";

    [ObservableProperty]
    private string ip = "";

    [ObservableProperty]
    private int port = 22;

    [ObservableProperty]
    private string login = "root";

    [ObservableProperty]
    private string password = "";

    [ObservableProperty] 
    private string installBtnContent = "Установить";
    

    public SelfHostedViewModel()
    {
        GuiLogSink.OnLog += (source, line) =>
        {
            if (source == "SshService" || source=="ServerDelivery")
                LogText += line;
        };
    }
    
    
    
    [RelayCommand]
    private async Task InstallServer()
    {
        InstallBtnContent = "Установка...";
        
       
        LogText = "";
        
        
        /*try
        {
            await Task.Run(() =>  SshService.DeploySelfHosted(ip, port, login, password));
        }
        catch (Exception ex)
        {
            Log.ForContext("SourceContext", "SshService").Error("{error}", ex.Message);
        }
        finally
        {
            InstallBtnContent = "Установить";
        }*/
        
        await SaveServer(ip, 7777, _jsonPath);
    }


    private async Task SaveServer(string ip, int port, string jsonPath)
    {
        List<string>? servers = new List<string>();
        
        var options = new JsonSerializerOptions()
        {
            WriteIndented = true
        };
        
        if (File.Exists(_jsonPath))
        {
            servers = JsonSerializer.Deserialize<List<string>>(File.ReadAllText(jsonPath)) ?? new List<string>(); 
        }
        
        servers.Add($"{ip}:{port}");
        var json = JsonSerializer.Serialize(servers, options);
        
        try
        {
            await File.WriteAllTextAsync(jsonPath, json);
        }
        catch (Exception e)
        {
            throw new JsonException("Ошибка записи сервера в selfhosted-servers.json " + e.Message, e);
        }
    }
}