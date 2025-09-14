using CommunityToolkit.Mvvm.Input;
using EmployeeTimeTrackingSystem.Basics;
using EmployeeTimeTrackingSystem.Calendar;
using EmployeeTimeTrackingSystem.Contract;
using EmployeeTimeTrackingSystem.Database;
using EmployeeTimeTrackingSystem.Home;
using EmployeeTimeTrackingSystem.Management;
using EmployeeTimeTrackingSystem.Settings;
using Grpc.Net.Client;
using ProtoBuf.Grpc.Client;

namespace EmployeeTimeTrackingSystem;

public class MainViewModel : ViewModelBase
{
    private bool homeViewVisibility;
    private bool calendarViewVisibility;
    private bool settingsViewVisibility;
    private bool managementViewVisibility;

    public CalendarViewModel CalendarViewModel { get; set; }
    public HomeViewModel HomeViewModel { get; set; }
    public SettingsViewModel SettingsViewModel { get; set; }
    public ManagementViewModel ManagementViewModel { get; set; }

    public RelayCommand NavigateToHomeViewCommand { get; }
    public RelayCommand NavigateToCalendarViewCommand { get; }
    public RelayCommand NavigateToSettingsViewCommand { get; }
    public RelayCommand NavigateToManagementViewCommand { get; }

    public MainViewModel()
    {
        SettingsViewModel = new SettingsViewModel();

        var channel = GrpcChannel.ForAddress("https://localhost:7432");
        var timeTrackingClient1 = channel.CreateGrpcService<ITimeTrackingService>();
        var userManagementClient = channel.CreateGrpcService<IUserManagementService>();

        var dbContext = new CalendarContext();
        dbContext.Database.EnsureCreated();

        HomeViewModel = new HomeViewModel(timeTrackingClient1);
        CalendarViewModel = new CalendarViewModel();
        ManagementViewModel = new ManagementViewModel(userManagementClient);

        NavigateToHomeViewCommand = new RelayCommand(SetHomeViewVisibility);
        NavigateToCalendarViewCommand = new RelayCommand(SetCalendarViewVisibility);
        NavigateToSettingsViewCommand = new RelayCommand(SetSettingsViewVisibility);
        NavigateToManagementViewCommand = new RelayCommand(SetManagementViewVisibility);

        SetHomeViewVisibility();
    }

    private void SetHomeViewVisibility()
    {
        CalendarViewVisibility = false;
        SettingsViewVisibility = false;
        ManagementViewVisibility = false;
        HomeViewVisibility = true;
    }

    private void SetCalendarViewVisibility()
    {
        HomeViewVisibility = false;
        SettingsViewVisibility = false;
        ManagementViewVisibility = false;
        CalendarViewVisibility = true;
    }

    private void SetSettingsViewVisibility()
    {
        HomeViewVisibility = false;
        CalendarViewVisibility = false;
        ManagementViewVisibility = false;
        SettingsViewVisibility = true;
    }

    private void SetManagementViewVisibility()
    {
        HomeViewVisibility = false;
        CalendarViewVisibility = false;
        SettingsViewVisibility = false;
        ManagementViewVisibility = true;
    }
    
    public bool HomeViewVisibility
    {
        get => homeViewVisibility;
        set
        {
            if (value != homeViewVisibility)
            {
                homeViewVisibility = value;
                OnPropertyChanged();
            }
        }
    }

    public bool CalendarViewVisibility
    {
        get => calendarViewVisibility;
        set
        {
            if (value != calendarViewVisibility)
            {
                calendarViewVisibility = value;
                OnPropertyChanged();
            }
        }
    }

    public bool SettingsViewVisibility
    {
        get => settingsViewVisibility;
        set
        {
            if (value != settingsViewVisibility)
            {
                settingsViewVisibility = value;
                OnPropertyChanged();
            }
        }
    }
    
    public bool ManagementViewVisibility
    {
        get => managementViewVisibility;
        set
        {
            if (value != managementViewVisibility)
            {
                managementViewVisibility = value;
                OnPropertyChanged();
            }
        }
    }
}