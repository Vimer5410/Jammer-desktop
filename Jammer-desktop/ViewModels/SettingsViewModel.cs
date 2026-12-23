using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Jammer_desktop.ViewModels;

public partial class SettingsViewModel : ViewModelBase
{
    private readonly SelfHostedViewModel _selfHosted = new SelfHostedViewModel();
    private readonly GeneralViewModel _general = new GeneralViewModel();
    private readonly LogViewModel _log = new LogViewModel();
    private readonly ServerManagementViewModel _server = new ServerManagementViewModel();
    
    
    [ObservableProperty] private ViewModelBase? _currentPage;
    
    [RelayCommand] public void RouteToSelfHostedPage() => CurrentPage = _selfHosted;

    [RelayCommand] public void RouteToGeneralPage() => CurrentPage = _general;

    [RelayCommand] public void RouteToLogPage() => CurrentPage = _log;
    
    [RelayCommand] public void RouteToServerManagementPage() => CurrentPage = _server;

    [RelayCommand]
    public void RouteBack() => CurrentPage = null;


}