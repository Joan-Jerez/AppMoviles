using System;
using System.Diagnostics;
using System.Net.Http;
using System.Windows.Input;
using AppMoviles.Models;
using AppMoviles.Services;
using AppMoviles.Views;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AppMoviles.ViewModels
{
    public partial class ChangePasswordViewModel : ObservableObject
    {
        private readonly AuthService _authService = new();
        private Command _cambiarCommand;

        [ObservableProperty]
        private string claveActual = string.Empty;

        [ObservableProperty]
        private string claveNueva = string.Empty;

        [ObservableProperty]
        private string claveConfirm = string.Empty;

        [ObservableProperty]
        private string errorMessage = string.Empty;

        [ObservableProperty]
        private string mensaje = string.Empty;

        [ObservableProperty]
        private bool isLoading = false;

        [ObservableProperty]
        private bool showSuccessMessage = false;

        public ICommand CambiarCommand => _cambiarCommand;
        public ICommand VoltarCommand { get; }

        public ChangePasswordViewModel()
        {
            _cambiarCommand = new Command(ExecuteCambiar, CanExecuteCambiar);
            VoltarCommand = new Command(ExecuteVolver);

            // Suscribirse a cambios de propiedades
            PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(ClaveActual) || 
                    e.PropertyName == nameof(ClaveNueva) || 
                    e.PropertyName == nameof(ClaveConfirm) || 
                    e.PropertyName == nameof(IsLoading))
                {
                    _cambiarCommand.ChangeCanExecute();
                    Debug.WriteLine($"[CHANGE PASSWORD VM] PropertyChanged: {e.PropertyName}, CanExecute: {CanExecuteCambiar()}");
                }
            };
        }

        private bool CanExecuteCambiar()
        {
            bool canExecute = !IsLoading && 
                             !string.IsNullOrWhiteSpace(ClaveActual) && 
                             !string.IsNullOrWhiteSpace(ClaveNueva) && 
                             !string.IsNullOrWhiteSpace(ClaveConfirm) &&
                             ClaveNueva.Length >= 6 &&
                             ClaveNueva == ClaveConfirm;
            Debug.WriteLine($"[CHANGE PASSWORD VM] CanExecuteCambiar - IsLoading: {IsLoading}, Fields filled: {!string.IsNullOrWhiteSpace(ClaveActual) && !string.IsNullOrWhiteSpace(ClaveNueva) && !string.IsNullOrWhiteSpace(ClaveConfirm)}, Match: {ClaveNueva == ClaveConfirm}, Result: {canExecute}");
            return canExecute;
        }

        private async void ExecuteCambiar()
        {
            try
            {
                ErrorMessage = string.Empty;
                Mensaje = string.Empty;
                ShowSuccessMessage = false;
                IsLoading = true;

                Debug.WriteLine("[CHANGE PASSWORD VM] Iniciando cambio de contrasena...");

                // Validaciones
                if (string.IsNullOrWhiteSpace(ClaveActual))
                {
                    ErrorMessage = "La contrasena actual es requerida";
                    return;
                }

                if (string.IsNullOrWhiteSpace(ClaveNueva) || ClaveNueva.Length < 6)
                {
                    ErrorMessage = "La contrasena nueva debe tener minimo 6 caracteres";
                    return;
                }

                if (ClaveNueva != ClaveConfirm)
                {
                    ErrorMessage = "Las contrasenas nuevas no coinciden";
                    return;
                }

                if (ClaveActual == ClaveNueva)
                {
                    ErrorMessage = "La contrasena nueva debe ser diferente a la actual";
                    return;
                }

                Debug.WriteLine("[CHANGE PASSWORD VM] Validaciones pasadas, llamando a API...");

                var response = await _authService.CambiarClave(ClaveActual, ClaveNueva);

                if (response?.Success == true)
                {
                    ShowSuccessMessage = true;
                    Mensaje = "Contrasena actualizada correctamente";
                    Debug.WriteLine($"[CHANGE PASSWORD VM] Exito: Contrasena cambiada");

                    // Limpiar campos
                    ClaveActual = string.Empty;
                    ClaveNueva = string.Empty;
                    ClaveConfirm = string.Empty;

                    // Volver despues de 2 segundos
                    await Task.Delay(2000);
                    if (Application.Current?.MainPage is NavigationPage navPage)
                    {
                        await navPage.PopAsync();
                    }
                }
                else
                {
                    ErrorMessage = response?.Message ?? "Error al cambiar la contrasena";
                    Debug.WriteLine($"[CHANGE PASSWORD VM] Error: {ErrorMessage}");
                }
            }
            catch (HttpRequestException ex)
            {
                ErrorMessage = ex.Message;
                Debug.WriteLine($"[ERROR HTTP] {ex}");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error: {ex.Message}";
                Debug.WriteLine($"[ERROR] {ex}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void ExecuteVolver()
        {
            try
            {
                Debug.WriteLine("[CHANGE PASSWORD VM] Volviendo...");
                if (Application.Current?.MainPage is NavigationPage navPage)
                {
                    navPage.PopAsync();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR VOLVER] {ex.Message}");
            }
        }
    }
}