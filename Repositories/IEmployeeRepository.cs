using WorkSphere.Desktop.Models;

namespace WorkSphere.Desktop.Repositories
{
    public interface IEmployeeRepository
    {
        Task<List<Employee>> GetAllEmployeesAsync();
        Task AddEmployeeAsync(Employee employee);
        Task DeleteEmployeeAsync(int employeeId);
        Task UpdateEmployeeAsync(Employee employee);

    }
}