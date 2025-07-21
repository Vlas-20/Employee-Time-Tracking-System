using EmployeeTimeTrackingSystem.Contract;
using EmployeeTimeTrackingSystem.Contract.Requests;

namespace EmployeeTimeTrackingSystem.Service;

public class TimeTrackingService : ITimeTrackingService
{
    public Task CheckIn(SendTimeRequest request)
    {
        Console.WriteLine($"Checking in {request.Time} with EmployeeId {request.EmployeeId}");
        return Task.CompletedTask;
    }

    public Task CheckOut(SendTimeRequest request)
    {
        throw new NotImplementedException();
    }

    public Task CheckBreak(SendTimeRequest request)
    {
        throw new NotImplementedException();
    }
}