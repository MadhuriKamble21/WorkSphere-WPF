using System.Collections.ObjectModel;
using System.Windows;
using WorkSphere.Desktop.Models;
using WorkSphere.Desktop.Services;
using System.Collections.Generic;
using System.Linq;

namespace WorkSphere.Desktop.ViewModels
{
    public class EmployeeViewModel : BaseViewModel
    {
        private readonly EmployeeService _employeeService;

        public EmployeeViewModel()
        {
            _employeeService = new EmployeeService();

            Employees = new ObservableCollection<Employee>();

            _ = LoadEmployees();
        }

        public ObservableCollection<Employee> Employees { get; set; }

        private List<Employee> _allEmployees = new();

        public ObservableCollection<string> Departments { get; set; }
    = new ObservableCollection<string>();

        private Employee _selectedEmployee;

        private string _searchText;

        public string SearchText
        {
            get => _searchText;
            set
            {
                SetProperty(ref _searchText, value);

                FilterEmployees();
            }
        }

        private string _selectedDepartment = "All";

        public string SelectedDepartment
        {
            get => _selectedDepartment;
            set
            {
                SetProperty(ref _selectedDepartment, value);

                FilterEmployees();
            }
        }

        public Employee SelectedEmployee
        {
            get => _selectedEmployee;
            set => SetProperty(ref _selectedEmployee, value);
        }

        public async Task LoadEmployees()
        {
            var employees = await _employeeService.GetAllEmployeesAsync();

            _allEmployees = employees;

            Employees.Clear();

            foreach (var employee in employees)
            {
                Employees.Add(employee);
            }

            LoadDepartments();
        }

        public async Task DeleteEmployee()
        {
            if (SelectedEmployee == null)
            {
                MessageBox.Show(
                    "Please select an employee",
                    "Warning",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "Are you sure you want to delete this employee?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                await _employeeService.DeleteEmployeeAsync(SelectedEmployee.Id);

                await LoadEmployees();

                MessageBox.Show(
                    "Employee deleted successfully",
                    "Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        private void FilterEmployees()
        {
            var filteredEmployees = _allEmployees.AsEnumerable();

            // Search filter
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                filteredEmployees = filteredEmployees.Where(e =>
                    e.FirstName.Contains(SearchText,
                        StringComparison.OrdinalIgnoreCase)

                    || e.LastName.Contains(SearchText,
                        StringComparison.OrdinalIgnoreCase)

                    || e.Email.Contains(SearchText,
                        StringComparison.OrdinalIgnoreCase)

                    || e.Department.Contains(SearchText,
                        StringComparison.OrdinalIgnoreCase));
            }

            // Department filter
            if (!string.IsNullOrWhiteSpace(SelectedDepartment)
                && SelectedDepartment != "All")
            {
                filteredEmployees = filteredEmployees.Where(e =>
                    e.Department == SelectedDepartment);
            }

            Employees.Clear();

            foreach (var employee in filteredEmployees)
            {
                Employees.Add(employee);
            }
        }

        private void LoadDepartments()
        {
            Departments.Clear();

            Departments.Add("All");

            var departmentList = _allEmployees
                .Select(e => e.Department)
                .Distinct()
                .OrderBy(d => d);

            foreach (var department in departmentList)
            {
                Departments.Add(department);
            }
        }
    }
}