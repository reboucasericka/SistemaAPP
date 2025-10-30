using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SistemaAPP.Models;
using SistemaAPP.Services;
using Microsoft.Maui.Storage;

namespace SistemaAPP.ViewModels
{
    public partial class ProfileViewModel : ObservableObject
    {
        private readonly IApiClientService _api;

        [ObservableProperty]
        private string name = "";

        [ObservableProperty]
        private string email = "";

        [ObservableProperty]
        private string phone = "";

        [ObservableProperty]
        private string specialty = "";

        [ObservableProperty]
        private string address = "";

        [ObservableProperty]
        private bool isEditing = false;

        [ObservableProperty]
        private bool isLoading = false;

        [ObservableProperty]
        private string errorMessage = "";

        [ObservableProperty]
        private string successMessage = "";

        private int professionalId;

        public ProfileViewModel(IApiClientService api)
        {
            _api = api;
        }

        [RelayCommand]
        public async Task LoadProfileAsync()
        {
            IsLoading = true;
            ErrorMessage = "";
            SuccessMessage = "";

            try
            {
                var professionalIdStr = await SecureStorage.Default.GetAsync("professional_id");
                if (int.TryParse(professionalIdStr, out professionalId))
                {
                    var professional = await _api.GetAsync<ProfessionalDto>($"professionals/{professionalId}");

                    if (professional != null)
                    {
                        Name = professional.Name;
                        Email = professional.Email;
                        Phone = professional.Phone;
                        Specialty = professional.Specialty;
                        Address = professional.Address;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Erro ao carregar perfil. Tente novamente.";
                System.Diagnostics.Debug.WriteLine($"Erro ao carregar perfil: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        public void StartEditing()
        {
            IsEditing = true;
            ErrorMessage = "";
            SuccessMessage = "";
        }

        [RelayCommand]
        public void CancelEditing()
        {
            IsEditing = false;
            ErrorMessage = "";
            SuccessMessage = "";
            // Reload profile to discard changes
            _ = LoadProfileAsync();
        }

        [RelayCommand]
        public async Task SaveProfileAsync()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                ErrorMessage = "Nome é obrigatório.";
                return;
            }

            IsLoading = true;
            ErrorMessage = "";
            SuccessMessage = "";

            try
            {
                var professional = new ProfessionalDto
                {
                    Id = professionalId,
                    Name = Name,
                    Email = Email,
                    Phone = Phone,
                    Specialty = Specialty,
                    Address = Address
                };

                var result = await _api.PostAsync<ProfessionalDto>($"professionals/{professionalId}", professional);

                if (result != null)
                {
                    SuccessMessage = "Perfil atualizado com sucesso!";
                    IsEditing = false;
                }
                else
                {
                    ErrorMessage = "Erro ao salvar perfil. Tente novamente.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Erro ao salvar perfil. Tente novamente.";
                System.Diagnostics.Debug.WriteLine($"Erro ao salvar perfil: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
