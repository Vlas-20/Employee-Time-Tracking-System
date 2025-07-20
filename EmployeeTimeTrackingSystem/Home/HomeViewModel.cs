using CommunityToolkit.Mvvm.Input;
using EmployeeTimeTrackingSystem.Basics;
using EmployeeTimeTrackingSystem.Database;

namespace EmployeeTimeTrackingSystem.Home;

public class HomeViewModel : ViewModelBase
{
    public RelayCommand CheckInCommand { get; }
    public RelayCommand StartBreakCommand { get; }
    public RelayCommand CheckOutCommand { get; }
    private readonly CalendarContext dbContext;

    public HomeViewModel(CalendarContext dbContext)
    {
        this.dbContext = dbContext;
        CheckInCommand = new RelayCommand(CheckIn);
        StartBreakCommand = new RelayCommand(StartBreak);
        CheckOutCommand = new RelayCommand(CheckOut);
    }

    private void CheckIn()
    {
        throw new NotImplementedException();
    }

    private void StartBreak()
    {
        throw new NotImplementedException();
    }

    private void CheckOut()
    {
        throw new NotImplementedException();
    }
}