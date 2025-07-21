using EmployeeTimeTrackingSystem.Contract.Requests;
using ProtoBuf.Grpc.Configuration;

namespace EmployeeTimeTrackingSystem.Contract;

[Service]
public interface ITimeTrackingService
{
    Task CheckIn(SendTimeRequest request);
    Task CheckOut(SendTimeRequest request);
    Task CheckBreak(SendTimeRequest request);
}