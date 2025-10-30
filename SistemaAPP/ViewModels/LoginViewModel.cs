using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SistemaAPP.Services;

namespace SistemaAPP.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly AuthService _authService;

        [ObservableProperty]
        private string email = string.Empty;

        [ObservableProperty]
        private string password = string.Empty;

        [ObservableProperty]
        private string errorMessage = string.Empty;

        public LoginViewModel(AuthService authService)
        {
            _authService = authService;
        }

        [RelayCommand]
        public async Task LoginAsync()
        {
            var success = await _authService.LoginAsync(Email, Password);
            if (!success)
            {
                ErrorMessage = "Credenciais inválidas. Tente novamente.";
                return;
            }

            await Shell.Current.GoToAsync("//DashboardPage");
        }
    }
}
