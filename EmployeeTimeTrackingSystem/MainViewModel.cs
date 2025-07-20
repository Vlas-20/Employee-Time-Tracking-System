using CommunityToolkit.Mvvm.Input;
using EmployeeTimeTrackingSystem.Basics;
using EmployeeTimeTrackingSystem.Calendar;
using EmployeeTimeTrackingSystem.Database;
using EmployeeTimeTrackingSystem.Database.DataModels;
using EmployeeTimeTrackingSystem.Home;

namespace EmployeeTimeTrackingSystem;

public class MainViewModel : ViewModelBase
{
    private bool homeViewVisibility;
    private bool calendarViewVisibility;

    public CalendarViewModel CalendarViewModel { get; set; }
    public HomeViewModel HomeViewModel { get; set; }

    public RelayCommand NavigateToHomeViewCommand { get; }
    public RelayCommand NavigateToCalendarViewCommand { get; }

    public MainViewModel()
    {
        var dbContext = new CalendarContext();
        dbContext.Database.EnsureCreated();
        
        HomeViewModel = new HomeViewModel(dbContext);
        CalendarViewModel = new CalendarViewModel();

        NavigateToHomeViewCommand = new RelayCommand(SetHomeViewVisibility);
        NavigateToCalendarViewCommand = new RelayCommand(SetCalendarViewVisibility);

        SetHomeViewVisibility();
    }

    private void SetHomeViewVisibility()
    {
        CalendarViewVisibility = false;
        HomeViewVisibility = true;
    }

    private void SetCalendarViewVisibility()
    {
        HomeViewVisibility = false;
        CalendarViewVisibility = true;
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
}