using System.Windows;

namespace EmployeeTimeTrackingSystem.Calendar;

public partial class CalendarView
{
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
        nameof(ViewModel), typeof(CalendarViewModel), typeof(CalendarView), new PropertyMetadata(default(CalendarViewModel)));

    public CalendarViewModel ViewModel
    {
        get => (CalendarViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public CalendarView()
    {
        InitializeComponent();
    }
}