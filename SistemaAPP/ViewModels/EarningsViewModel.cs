using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SistemaAPP.Models;
using SistemaAPP.Services;

namespace SistemaAPP.ViewModels
{
    public partial class EarningsViewModel : ObservableObject
    {
        private readonly IApiClientService _api;

        [ObservableProperty]
        private decimal earnings;

        [ObservableProperty]
        private string periodTitle = "Hoje";

        [ObservableProperty]
        private string selectedPeriod = "Dia";

        [ObservableProperty]
        private bool isLoading = false;

        [ObservableProperty]
        private DateTime selectedDate = DateTime.Now;

        [ObservableProperty]
        private List<AppointmentDto> appointments = new();

        public EarningsViewModel(IApiClientService api)
        {
            _api = api;
        }

        [RelayCommand]
        public async Task LoadEarningsAsync()
        {
            IsLoading = true;
            
            try
            {
                var appointmentsList = await _api.GetAsync<List<AppointmentDto>>("appointments/my-appointments");

                if (appointmentsList != null)
                {
                    Appointments = appointmentsList;
                    CalculateEarnings();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao carregar faturamento: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        public void SetPeriod(string period)
        {
            SelectedPeriod = period;
            CalculateEarnings();
        }

        private void CalculateEarnings()
        {
            var filtered = SelectedPeriod switch
            {
                "Dia" => Appointments.Where(a => a.StartTime.Date == SelectedDate.Date),
                "Semana" => Appointments.Where(a => IsInSameWeek(a.StartTime, SelectedDate)),
                "Mês" => Appointments.Where(a => a.StartTime.Month == SelectedDate.Month && a.StartTime.Year == SelectedDate.Year),
                _ => Appointments
            };

            Earnings = filtered.Sum(a => a.ServicePrice);

            PeriodTitle = SelectedPeriod switch
            {
                "Dia" => $"Hoje ({SelectedDate:dd/MM/yyyy})",
                "Semana" => $"Esta Semana ({GetWeekRange(SelectedDate)})",
                "Mês" => $"Este Mês ({SelectedDate:MMMM/yyyy})",
                _ => "Período Selecionado"
            };
        }

        private static bool IsInSameWeek(DateTime date1, DateTime date2)
        {
            var startOfWeek1 = date1.AddDays(-(int)date1.DayOfWeek);
            var startOfWeek2 = date2.AddDays(-(int)date2.DayOfWeek);
            return startOfWeek1.Date == startOfWeek2.Date;
        }

        private static string GetWeekRange(DateTime date)
        {
            var startOfWeek = date.AddDays(-(int)date.DayOfWeek);
            var endOfWeek = startOfWeek.AddDays(6);
            return $"{startOfWeek:dd/MM} - {endOfWeek:dd/MM}";
        }
    }
}
