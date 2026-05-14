using Microsoft.Data.SqlClient;

namespace WorkSphere.Desktop.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString =
            @"Server=localhost;
              Database=WorkSphereDB;
              Trusted_Connection=True;
              TrustServerCertificate=True;";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}