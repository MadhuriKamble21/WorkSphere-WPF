using System.Windows;
using Microsoft.Data.SqlClient;
using WorkSphere.Desktop.Services;

namespace WorkSphere.Desktop
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            TestDatabaseConnection();
        }

        private void TestDatabaseConnection()
        {
            try
            {
                DatabaseService databaseService = new DatabaseService();

                using SqlConnection connection = databaseService.GetConnection();

                connection.Open();

                MessageBox.Show(
                    "Database Connected Successfully!",
                    "Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );

                connection.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Database Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }
    }
}