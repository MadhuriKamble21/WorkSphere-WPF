using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WorkSphere.Desktop.Commands;
using WorkSphere.Desktop.Services;

namespace WorkSphere.Desktop.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly AuthService _authService;

        public LoginViewModel()
        {
            _authService = new AuthService();

            LoginCommand = new RelayCommand(async obj =>
            {
                var passwordBox = obj as PasswordBox;

                if (passwordBox != null)
                {
                    Password = passwordBox.Password;
                }

                await Login();
            });
        }

        private string _username;

        public string Username
        {
            get => _username;
            set => SetProperty(ref _username, value);
        }

        private string _password;

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public ICommand LoginCommand { get; }

        private async Task Login()
        {
            if (string.IsNullOrWhiteSpace(Username) ||
                string.IsNullOrWhiteSpace(Password))
            {
                MessageBox.Show(
                    "Enter username and password",
                    "Validation",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            bool isValid = await _authService.LoginAsync(Username, Password);

            if (isValid)
            {
                var dashboard = new Views.DashboardView();
                dashboard.Show();

                Application.Current.Windows[0]?.Close();
            }
            else
            {
                MessageBox.Show(
                    "Invalid Credentials",
                    "Login Failed",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}