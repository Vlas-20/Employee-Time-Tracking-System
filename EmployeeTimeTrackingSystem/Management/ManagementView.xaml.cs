using System.Windows;

namespace EmployeeTimeTrackingSystem.Management;

public partial class ManagementView
{
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
        nameof(ViewModel), typeof(ManagementViewModel), typeof(ManagementView), new PropertyMetadata(default(ManagementViewModel)));

    public ManagementViewModel ViewModel
    {
        get => (ManagementViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }
    
    public ManagementView()
    {
        InitializeComponent();
    }
}