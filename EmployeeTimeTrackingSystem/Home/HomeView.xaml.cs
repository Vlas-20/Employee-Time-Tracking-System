using System.Windows;

namespace EmployeeTimeTrackingSystem.Home;

public partial class HomeView
{
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
        nameof(ViewModel), typeof(HomeViewModel), typeof(HomeView), new PropertyMetadata(default(HomeViewModel)));

    public HomeViewModel ViewModel
    {
        get => (HomeViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public HomeView()
    {
        InitializeComponent();
    }
}