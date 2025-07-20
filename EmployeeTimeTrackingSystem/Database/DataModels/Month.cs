using System.Security.AccessControl;

namespace EmployeeTimeTrackingSystem.Database.DataModels;

public class Month
{
    public Guid MonthId { get; set; }
    public string MonthName { get; set; }
    public string Year { get; set; }
    
    public List<Day> Days { get;}
    
    public Guid EmployeeId { get; set; }
    public Employee Employee { get; set; }

    public Month()
    {
        Days = new List<Day>();
    }
}