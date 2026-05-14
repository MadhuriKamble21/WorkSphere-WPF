using Microsoft.Data.SqlClient;
using System.Threading.Tasks;

namespace WorkSphere.Desktop.Services
{
    public class AuthService
    {
        private readonly DatabaseService _databaseService;

        public AuthService()
        {
            _databaseService = new DatabaseService();
        }

        public async Task<bool> LoginAsync(string username, string password)
        {
            try
            {
                using SqlConnection connection = _databaseService.GetConnection();
                await connection.OpenAsync();

                string query = @"
                    SELECT COUNT(1)
                    FROM Users
                    WHERE Username = @Username AND Password = @Password";

                using SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Username", username);
                command.Parameters.AddWithValue("@Password", password);

                int result = (int)await command.ExecuteScalarAsync();

                return result == 1;
            }
            catch
            {
                return false;
            }
        }
    }
}