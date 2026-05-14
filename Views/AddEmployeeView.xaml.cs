using System;
using System.Windows;
using WorkSphere.Desktop.Models;
using WorkSphere.Desktop.Services;

namespace WorkSphere.Desktop.Views
{
    public partial class AddEmployeeView : Window
    {
        private readonly EmployeeService _employeeService;

        public AddEmployeeView()
        {
            InitializeComponent();

            _employeeService = new EmployeeService();
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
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

                Employee employee = new Employee
                {
                    FirstName = FirstNameTextBox.Text,
                    LastName = LastNameTextBox.Text,
                    Email = EmailTextBox.Text,
                    Department = DepartmentTextBox.Text,
                    Designation = DesignationTextBox.Text,
                    Salary = salary,
                    JoiningDate = DateTime.Now
                };

                await _employeeService.AddEmployeeAsync(employee);

                MessageBox.Show(
                    "Employee Added Successfully!",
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