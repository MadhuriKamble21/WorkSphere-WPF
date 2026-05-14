using System.Windows;
using WorkSphere.Desktop.ViewModels;

namespace WorkSphere.Desktop.Views
{
    public partial class EmployeeView : Window
    {
        private readonly EmployeeViewModel _viewModel;

        public EmployeeView()
        {
            InitializeComponent();

            _viewModel = new EmployeeViewModel();

            DataContext = _viewModel;
        }

        private async void AddEmployeeButton_Click(object sender, RoutedEventArgs e)
        {
            AddEmployeeView addEmployeeView = new AddEmployeeView();

            bool? result = addEmployeeView.ShowDialog();

            if (result == true)
            {
                await _viewModel.LoadEmployees();
            }
        }

        private async void DeleteEmployeeButton_Click(object sender, RoutedEventArgs e)
        {
            await _viewModel.DeleteEmployee();
        }

        private async void EditEmployeeButton_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel.SelectedEmployee == null)
            {
                MessageBox.Show(
                    "Please select an employee",
                    "Warning",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            EditEmployeeView editEmployeeView =
                new EditEmployeeView(_viewModel.SelectedEmployee);

            bool? result = editEmployeeView.ShowDialog();

            if (result == true)
            {
                await _viewModel.LoadEmployees();
            }
        }
    }
}