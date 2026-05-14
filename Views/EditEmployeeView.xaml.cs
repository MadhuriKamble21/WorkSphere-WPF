using System;
using System.Windows;
using WorkSphere.Desktop.Models;
using WorkSphere.Desktop.Services;

namespace WorkSphere.Desktop.Views
{
    public partial class EditEmployeeView : Window
    {
        private readonly EmployeeService _employeeService;
        private readonly Employee _employee;

        public EditEmployeeView(Employee employee)
        {
            InitializeComponent();

            _employeeService = new EmployeeService();

            _employee = employee;

            LoadEmployeeData();
        }

        private void LoadEmployeeData()
        {
            FirstNameTextBox.Text = _employee.FirstName;
            LastNameTextBox.Text = _employee.LastName;
            EmailTextBox.Text = _employee.Email;
            DepartmentTextBox.Text = _employee.Department;
            DesignationTextBox.Text = _employee.Designation;
            SalaryTextBox.Text = _employee.Salary.ToString();
        }

        private async void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Required validation
                if (string.IsNullOrWhiteSpace(FirstNameTextBox.Text) ||
                    string.IsNullOrWhiteSpace(LastNameTextBox.Text) ||
                    string.IsNullOrWhiteSpace(EmailTextBox.Text) ||
                    string.IsNullOrWhiteSpace(DepartmentTextBox.Text) ||
                    string.IsNullOrWhiteSpace(DesignationTextBox.Text) ||
                    string.IsNullOrWhiteSpace(SalaryTextBox.Text))
                {
                    MessageBox.Show(
                        "All fields are required",
                        "Validation",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    return;
                }

                // Email validation
                if (!EmailTextBox.Text.Contains("@"))
                {
                    MessageBox.Show(
                        "Enter valid email address",
                        "Validation",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    return;
                }

                // Salary validation
                if (!decimal.TryParse(SalaryTextBox.Text, out decimal salary))
                {
                    MessageBox.Show(
                        "Salary must be numeric",
                        "Validation",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    return;
                }

                _employee.FirstName = FirstNameTextBox.Text;
                _employee.LastName = LastNameTextBox.Text;
                _employee.Email = EmailTextBox.Text;
                _employee.Department = DepartmentTextBox.Text;
                _employee.Designation = DesignationTextBox.Text;
                _employee.Salary = salary;

                await _employeeService.UpdateEmployeeAsync(_employee);

                MessageBox.Show(
                    "Employee updated successfully",
                    "Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }


    }
}