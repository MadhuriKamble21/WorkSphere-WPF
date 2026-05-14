using Microsoft.Data.SqlClient;
using WorkSphere.Desktop.Models;
using WorkSphere.Desktop.Services;

namespace WorkSphere.Desktop.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly DatabaseService _databaseService;

        public EmployeeRepository()
        {
            _databaseService = new DatabaseService();
        }

        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            List<Employee> employees = new List<Employee>();

            try
            {
                using SqlConnection connection = _databaseService.GetConnection();

                await connection.OpenAsync();

                string query = "SELECT * FROM Employees";

                using SqlCommand command = new SqlCommand(query, connection);

                using SqlDataReader reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    Employee employee = new Employee
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        FirstName = reader["FirstName"].ToString(),
                        LastName = reader["LastName"].ToString(),
                        Email = reader["Email"].ToString(),
                        Phone = reader["Phone"].ToString(),
                        Department = reader["Department"].ToString(),
                        Designation = reader["Designation"].ToString(),
                        Salary = Convert.ToDecimal(reader["Salary"]),
                        JoiningDate = Convert.ToDateTime(reader["JoiningDate"]),
                        CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                    };

                    employees.Add(employee);
                }

                connection.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching employees: " + ex.Message);
            }

            return employees;
        }

        public async Task AddEmployeeAsync(Employee employee)
        {
            try
            {
                using SqlConnection connection = _databaseService.GetConnection();

                await connection.OpenAsync();

                string query = @"
            INSERT INTO Employees
            (
                FirstName,
                LastName,
                Email,
                Department,
                Designation,
                Salary,
                JoiningDate
            )
            VALUES
            (
                @FirstName,
                @LastName,
                @Email,
                @Department,
                @Designation,
                @Salary,
                @JoiningDate
            )";

                using SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@FirstName", employee.FirstName);
                command.Parameters.AddWithValue("@LastName", employee.LastName);
                command.Parameters.AddWithValue("@Email", employee.Email);
                command.Parameters.AddWithValue("@Department", employee.Department);
                command.Parameters.AddWithValue("@Designation", employee.Designation);
                command.Parameters.AddWithValue("@Salary", employee.Salary);
                command.Parameters.AddWithValue("@JoiningDate", employee.JoiningDate);

                await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding employee: " + ex.Message);
            }
        }

        public async Task DeleteEmployeeAsync(int employeeId)
        {
            try
            {
                using SqlConnection connection = _databaseService.GetConnection();

                await connection.OpenAsync();

                string query = "DELETE FROM Employees WHERE Id = @Id";

                using SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@Id", employeeId);

                await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting employee: " + ex.Message);
            }
        }

        public async Task UpdateEmployeeAsync(Employee employee)
        {
            try
            {
                using SqlConnection connection = _databaseService.GetConnection();

                await connection.OpenAsync();

                string query = @"
            UPDATE Employees
            SET
                FirstName = @FirstName,
                LastName = @LastName,
                Email = @Email,
                Department = @Department,
                Designation = @Designation,
                Salary = @Salary
            WHERE Id = @Id";

                using SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@Id", employee.Id);
                command.Parameters.AddWithValue("@FirstName", employee.FirstName);
                command.Parameters.AddWithValue("@LastName", employee.LastName);
                command.Parameters.AddWithValue("@Email", employee.Email);
                command.Parameters.AddWithValue("@Department", employee.Department);
                command.Parameters.AddWithValue("@Designation", employee.Designation);
                command.Parameters.AddWithValue("@Salary", employee.Salary);

                await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating employee: " + ex.Message);
            }
        }
    }
}