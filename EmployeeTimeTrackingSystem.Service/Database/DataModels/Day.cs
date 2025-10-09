namespace EmployeeTimeTrackingSystem.Service.Database.DataModels;

public class Day
{
    public Guid DayId { get; set; }
    public int DayNumber { get; set; }

    public List<TimeEntry> TimeEntries { get; }
    
    public Guid MonthId { get; set; }
    public Month Month { get; set; }

    public Day()
    {
        TimeEntries = new List<TimeEntry>();
    }
}