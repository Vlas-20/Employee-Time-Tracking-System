using ProtoBuf;

namespace EmployeeTimeTrackingSystem.Contract.Requests;

[ProtoContract]
public class SubmitPersonRequest
{
    [ProtoMember(1)] 
    public Guid PersonGuid { get; set; }
    [ProtoMember(2)] 
    public string PersonName { get; set; }
}