using CommunityToolkit.Mvvm.Input;
using EmployeeTimeTrackingSystem.Basics;
using EmployeeTimeTrackingSystem.Calendar;
using EmployeeTimeTrackingSystem.Database;
using EmployeeTimeTrackingSystem.Database.DataModels;
using EmployeeTimeTrackingSystem.Home;
using EmployeeTimeTrackingSystem.Settings;

namespace EmployeeTimeTrackingSystem;

public class MainViewModel : ViewModelBase
{
    private bool homeViewVisibility;
    private bool calendarViewVisibility;
    private bool settingsViewVisibility;

    public CalendarViewModel CalendarViewModel { get; set; }
    public HomeViewModel HomeViewModel { get; set; }
    public SettingsViewModel SettingsViewModel { get; set; }

    public RelayCommand NavigateToHomeViewCommand { get; }
    public RelayCommand NavigateToCalendarViewCommand { get; }
    public RelayCommand NavigateToSettingsViewCommand { get; }

    public MainViewModel()
    {
        SettingsViewModel = new SettingsViewModel();
        
        var dbContext = new CalendarContext();
        dbContext.Database.EnsureCreated();
        
        HomeViewModel = new HomeViewModel(dbContext);
        CalendarViewModel = new CalendarViewModel();

        NavigateToHomeViewCommand = new RelayCommand(SetHomeViewVisibility);
        NavigateToCalendarViewCommand = new RelayCommand(SetCalendarViewVisibility);
        NavigateToSettingsViewCommand = new RelayCommand(SetSettingsViewVisibility);

        SetHomeViewVisibility();
    }

    private void SetHomeViewVisibility()
    {
        CalendarViewVisibility = false;
        SettingsViewVisibility = false;
        HomeViewVisibility = true;
    }

    private void SetCalendarViewVisibility()
    {
        HomeViewVisibility = false;
        SettingsViewVisibility = false;
        CalendarViewVisibility = true;
    }

    private void SetSettingsViewVisibility()
    {
        HomeViewVisibility = false;
        CalendarViewVisibility = false;
        SettingsViewVisibility = true;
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
}