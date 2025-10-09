namespace EmployeeTimeTrackingSystem.Service.Database.DataModels;

public class TimeEntry
{
    public Guid EntryId { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }

    public Guid DayId { get; set; }
    public Day Day { get; set; }
}