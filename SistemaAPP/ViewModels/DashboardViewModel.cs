using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SistemaAPP.Models;
using SistemaAPP.Services;
using Microsoft.Maui.Storage;

namespace SistemaAPP.ViewModels
{
    public partial class DashboardViewModel : ObservableObject
    {
        private readonly IApiClientService _api;

        [ObservableProperty] 
        private decimal monthlyEarnings;

        [ObservableProperty] 
        private int totalAppointments;

        [ObservableProperty] 
        private int upcomingAppointments;

        [ObservableProperty] 
        private string greeting = "Olá!";

        [ObservableProperty]
        private bool isLoading = false;

        [ObservableProperty]
        private DateTime currentDate = DateTime.Now;

        public DashboardViewModel(IApiClientService api) 
        { 
            _api = api; 
        }

        [RelayCommand]
        public async Task LoadDashboardAsync()
        {
            IsLoading = true;
            
            try
            {
                var appointments = await _api.GetAsync<List<AppointmentDto>>("appointments/my-appointments");

                if (appointments is null) return;

                TotalAppointments = appointments.Count;

                UpcomingAppointments = appointments.Count(a => a.StartTime > DateTime.Now);

                MonthlyEarnings = appointments.Where(a => a.StartTime.Month == DateTime.Now.Month)
                                              .Sum(a => a.ServicePrice);

                var userEmail = await SecureStorage.Default.GetAsync("user_email");
                Greeting = $"Bom dia, {userEmail ?? "Usuário"}!";
            }
            catch (Exception ex)
            {
                // Log error or show user-friendly message
                System.Diagnostics.Debug.WriteLine($"Erro ao carregar dashboard: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
