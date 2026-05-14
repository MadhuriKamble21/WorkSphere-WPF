using WorkSphere.Desktop.Services;

namespace WorkSphere.Desktop.ViewModels
{
    public class DashboardViewModel : BaseViewModel
    {
        private readonly EmployeeService _employeeService;

        public DashboardViewModel()
        {
            _employeeService = new EmployeeService();

            _ = LoadDashboardData();
        }

        private int _totalEmployees;

        public int TotalEmployees
        {
            get => _totalEmployees;
            set => SetProperty(ref _totalEmployees, value);
        }

        private int _totalDepartments;

        public int TotalDepartments
        {
            get => _totalDepartments;
            set => SetProperty(ref _totalDepartments, value);
        }

        private async Task LoadDashboardData()
        {
            var employees = await _employeeService.GetAllEmployeesAsync();

            TotalEmployees = employees.Count;

            TotalDepartments = employees
                .Select(e => e.Department)
                .Distinct()
                .Count();
        }
    }
}