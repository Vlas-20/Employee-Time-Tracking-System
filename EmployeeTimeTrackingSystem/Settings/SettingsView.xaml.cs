using System.Windows;
using System.Windows.Controls;

namespace EmployeeTimeTrackingSystem.Settings;

public partial class SettingsView
{
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
        nameof(ViewModel), typeof(SettingsViewModel), typeof(SettingsView), new PropertyMetadata(default(SettingsViewModel)));

    public SettingsViewModel ViewModel
    {
        get => (SettingsViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public SettingsView()
    {
        InitializeComponent();
    }
}