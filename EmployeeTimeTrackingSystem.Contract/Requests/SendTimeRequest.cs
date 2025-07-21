using ProtoBuf;

namespace EmployeeTimeTrackingSystem.Contract.Requests;

[ProtoContract]
public class SendTimeRequest
{
    [ProtoMember(1)]
    public Guid EmployeeId { get; set; }
    [ProtoMember(2)]
    public DateTime Time { get; set; }
}