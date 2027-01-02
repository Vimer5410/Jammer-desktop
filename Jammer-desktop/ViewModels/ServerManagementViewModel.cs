using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Jammer_desktop.Views;

namespace Jammer_desktop.ViewModels;

public class ServerManagementViewModel : ViewModelBase
{
    public ObservableCollection<string> ServersComboBoxItems { get; } = new();
    
    private static readonly string _jsonPath =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Jammer", "selfhosted-servers.json");


    public async Task GetServersComboBoxItemsAsync()
    {
        ServersComboBoxItems.Clear();

        if (File.Exists(_jsonPath))
        {
            var json = await File.ReadAllTextAsync(_jsonPath);    
            var servers = JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
            for (int i = 0; i < servers.Count; i++)
            {
                ServersComboBoxItems.Add(servers[i]);
            }
        }
        
    }
}