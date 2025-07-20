using CommunityToolkit.Mvvm.Input;
using EmployeeTimeTrackingSystem.Basics;

namespace EmployeeTimeTrackingSystem.Home;

public class HomeViewModel : ViewModelBase
{
    public RelayCommand CheckInCommand { get; }
    public RelayCommand StartBreakCommand { get; }
    public RelayCommand CheckOutCommand { get; }

    public HomeViewModel()
    {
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