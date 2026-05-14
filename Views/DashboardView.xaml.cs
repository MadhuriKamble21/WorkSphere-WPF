using System.Windows;
using WorkSphere.Desktop.ViewModels;

namespace WorkSphere.Desktop.Views
{
    public partial class DashboardView : Window
    {
        public DashboardView()
        {
            InitializeComponent();

            DataContext = new DashboardViewModel();
        }

        private void EmployeesButton_Click(object sender, RoutedEventArgs e)
        {
            EmployeeView employeeView = new EmployeeView();

            employeeView.Show();
        }
    }
}