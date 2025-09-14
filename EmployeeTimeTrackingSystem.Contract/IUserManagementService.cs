using EmployeeTimeTrackingSystem.Contract.Requests;
using ProtoBuf.Grpc.Configuration;

namespace EmployeeTimeTrackingSystem.Contract;

[Service]
public interface IUserManagementService
{
    Task SubmitPerson(SubmitPersonRequest request);
}