using EmployeeTimeTrackingSystem.Basics;

namespace EmployeeTimeTrackingSystem.Settings;

public class AppSettings : ViewModelBase
{
    private string name;
    private string surname;
    private string email;
    private Guid employeeId;
    private string databasePath;
    
    
    public string Name
    {
        get => name;
        set
        {
            if (name != value)
            {
                name = value;
                OnPropertyChanged();
            }
        }
    }
    
    public string Surname
    {
        get => surname;
        set
        {
            if (surname != value)
            {
                surname = value;
                OnPropertyChanged();
            }
        }
    }
    
    public string Email
    {
        get => email;
        set
        {
            if (email != value)
            {
                email = value;
                OnPropertyChanged();
            }
        }
    }
    
    public Guid EmployeeId
    {
        get => employeeId;
        set
        {
            if (employeeId != value)
            {
                employeeId = value;
                OnPropertyChanged();
            }
        }
    }
    
    public string DatabasePath
    {
        get => databasePath;
        set
        {
            if (databasePath != value)
            {
                databasePath = value;
                OnPropertyChanged();
            }
        }
    }
}