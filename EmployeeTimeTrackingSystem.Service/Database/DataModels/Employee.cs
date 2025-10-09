namespace EmployeeTimeTrackingSystem.Service.Database.DataModels;

public class Employee
{
    public Guid EmployeeId { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public string Email { get; set; }

    public List<Month> Months { get; }

    public Employee()
    {
        Months = new List<Month>();
    }
}