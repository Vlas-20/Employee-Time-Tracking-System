using EmployeeTimeTrackingSystem.Contract;
using EmployeeTimeTrackingSystem.Contract.Requests;

namespace EmployeeTimeTrackingSystem.Service;

public class UserManagementService : IUserManagementService
{
    public Task SubmitPerson(SubmitPersonRequest request)
    {
        Console.WriteLine($"Add new person with Guid: {request.PersonGuid} and Name: {request.PersonName}");
        return Task.CompletedTask;
    }
}