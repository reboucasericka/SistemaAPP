using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SistemaAPP.Models;
using SistemaAPP.Services;
using System.Collections.ObjectModel;

namespace SistemaAPP.ViewModels
{
    public partial class ScheduleViewModel : ObservableObject
    {
        private readonly IApiClientService _api;

        [ObservableProperty]
        private ObservableCollection<AppointmentDto> appointments = new();

        [ObservableProperty]
        private ObservableCollection<AppointmentDto> filteredAppointments = new();

        [ObservableProperty]
        private string selectedFilter = "Dia";

        [ObservableProperty]
        private bool isLoading = false;

        [ObservableProperty]
        private DateTime selectedDate = DateTime.Now;

        public ScheduleViewModel(IApiClientService api)
        {
            _api = api;
        }

        [RelayCommand]
        public async Task LoadAppointmentsAsync()
        {
            IsLoading = true;
            
            try
            {
                var appointmentsList = await _api.GetAsync<List<AppointmentDto>>("appointments/my-appointments");

                if (appointmentsList != null)
                {
                    Appointments.Clear();
                    foreach (var appointment in appointmentsList)
                    {
                        Appointments.Add(appointment);
                    }
                }

                ApplyFilter();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao carregar agendamentos: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        public void ApplyFilter()
        {
            FilteredAppointments.Clear();

            var filtered = SelectedFilter switch
            {
                "Dia" => Appointments.Where(a => a.StartTime.Date == SelectedDate.Date),
                "Semana" => Appointments.Where(a => IsInSameWeek(a.StartTime, SelectedDate)),
                "Mês" => Appointments.Where(a => a.StartTime.Month == SelectedDate.Month && a.StartTime.Year == SelectedDate.Year),
                _ => Appointments
            };

            foreach (var appointment in filtered.OrderBy(a => a.StartTime))
            {
                FilteredAppointments.Add(appointment);
            }
        }

        [RelayCommand]
        public void SetFilter(string filter)
        {
            SelectedFilter = filter;
            ApplyFilter();
        }

        private static bool IsInSameWeek(DateTime date1, DateTime date2)
        {
            var startOfWeek1 = date1.AddDays(-(int)date1.DayOfWeek);
            var startOfWeek2 = date2.AddDays(-(int)date2.DayOfWeek);
            return startOfWeek1.Date == startOfWeek2.Date;
        }
    }
}
