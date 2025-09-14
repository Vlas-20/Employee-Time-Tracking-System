using CommunityToolkit.Mvvm.Input;
using EmployeeTimeTrackingSystem.Basics;
using EmployeeTimeTrackingSystem.Contract;
using EmployeeTimeTrackingSystem.Contract.Requests;

namespace EmployeeTimeTrackingSystem.Home;

public class HomeViewModel : ViewModelBase
{
    public RelayCommand CheckInCommand { get; }
    public RelayCommand StartBreakCommand { get; }
    public RelayCommand CheckOutCommand { get; }
    private readonly ITimeTrackingService timeTrackingClient;

    public HomeViewModel(ITimeTrackingService timeTrackingClient)
    {
        this.timeTrackingClient = timeTrackingClient;
        CheckInCommand = new RelayCommand(CheckIn);
        StartBreakCommand = new RelayCommand(StartBreak);
        CheckOutCommand = new RelayCommand(CheckOut);
    }

    private async void CheckIn()
    {
        try
        {
            await timeTrackingClient.CheckIn(new SendTimeRequest()
            {
                EmployeeId = new Guid("6DDBA5C2-0534-40FF-A908-0EB63527B981"),
                Time = DateTime.Now
            });
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }

    private async void StartBreak()
    {
        try
        {
            await timeTrackingClient.CheckBreak(new SendTimeRequest()
            {
                EmployeeId = new Guid("6DDBA5C2-0534-40FF-A908-0EB63527B981"),
                Time = DateTime.Now
            });
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }

    private async void CheckOut()
    {
        try
        {
            await timeTrackingClient.CheckOut(new SendTimeRequest()
            {
                EmployeeId = new Guid("6DDBA5C2-0534-40FF-A908-0EB63527B981"),
                Time = DateTime.Now
            });
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }
}