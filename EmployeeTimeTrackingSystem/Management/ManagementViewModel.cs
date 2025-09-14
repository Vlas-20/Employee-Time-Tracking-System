using CommunityToolkit.Mvvm.Input;
using EmployeeTimeTrackingSystem.Basics;
using EmployeeTimeTrackingSystem.Contract;
using EmployeeTimeTrackingSystem.Contract.Requests;

namespace EmployeeTimeTrackingSystem.Management;

public class ManagementViewModel : ViewModelBase
{
    private readonly IUserManagementService userManagementClient;
    private string personName;
    private Guid personGuid;
    public RelayCommand SubmitPersonCommand { get; }
    public RelayCommand ResetFormCommand { get; }

    public ManagementViewModel(IUserManagementService userManagementClient)
    {
        this.userManagementClient = userManagementClient;
        SubmitPersonCommand = new RelayCommand(SubmitPerson);
        ResetFormCommand = new RelayCommand(ResetForm);

        PersonGuid = Guid.NewGuid();
    }

    private async void SubmitPerson()
    {
        await userManagementClient.SubmitPerson(new SubmitPersonRequest()
        {
            PersonName = PersonName,
            PersonGuid = PersonGuid
        });
    }

    private async void ResetForm()
    {
        throw new NotImplementedException();
    }

    public Guid PersonGuid
    {
        get => personGuid;
        set
        {
            if (personGuid != value)
            {
                personGuid = value;
                OnPropertyChanged();
            }
        }
    }

    public string PersonName
    {
        get => personName;
        set
        {
            if (personName != value)
            {
                personName = value;
                OnPropertyChanged();
            }
        }
    }
}