using System;
using System.Diagnostics;
using System.Net.Http;
using System.Windows.Input;
using AppMoviles.Models;
using AppMoviles.Services;
using AppMoviles.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Text.Json;

namespace AppMoviles.ViewModels
{
    public partial class ForgotPasswordViewModel : ObservableObject
    {
        private readonly AuthService _authService = new();
        private Command _enviarCommand;

        [ObservableProperty]
        private string matricula = string.Empty;

        [ObservableProperty]
        private string mensaje = string.Empty;

        [ObservableProperty]
        private string errorMessage = string.Empty;

        [ObservableProperty]
        private bool isLoading = false;

        [ObservableProperty]
        private bool showSuccessMessage = false;

        public ICommand EnviarCommand => _enviarCommand;
        public ICommand VoltarLoginCommand { get; }

        public ForgotPasswordViewModel()
        {
            _enviarCommand = new Command(ExecuteEnviar, CanExecuteEnviar);
            VoltarLoginCommand = new Command(ExecuteVoltarLogin);
            
            // Suscribirse a cambios de propiedades para re-evaluar el comando
            PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(Matricula) || e.PropertyName == nameof(IsLoading))
                {
                    _enviarCommand.ChangeCanExecute();
                }
            };
        }

        private bool CanExecuteEnviar()
        {
            Debug.WriteLine($"[FORGOT PASSWORD VM] CanExecuteEnviar - IsLoading: {IsLoading}, Matricula: {Matricula}");
            return !IsLoading && !string.IsNullOrWhiteSpace(Matricula);
        }

        private async void ExecuteEnviar()
        {
            try
            {
                ErrorMessage = string.Empty;
                Mensaje = string.Empty;
                ShowSuccessMessage = false;
                IsLoading = true;

                Debug.WriteLine("[FORGOT PASSWORD VM] Iniciando solicitud de restablecimiento...");
                Debug.WriteLine($"[FORGOT PASSWORD VM] Matricula: {Matricula}");

                if (string.IsNullOrWhiteSpace(Matricula))
                {
                    ErrorMessage = "La matricula es requerida";
                    Debug.WriteLine("[FORGOT PASSWORD VM] Error: Matricula vacia");
                    return;
                }

                Debug.WriteLine("[FORGOT PASSWORD VM] Llamando a AuthService.OlvidarClave()...");
                var response = await _authService.OlvidarClave(Matricula);

                Debug.WriteLine($"[FORGOT PASSWORD] Response Success: {response?.Success}");
                Debug.WriteLine($"[FORGOT PASSWORD] Correo: {response?.Data?.Correo}");
                Debug.WriteLine($"[FORGOT PASSWORD] Mensaje API: {response?.Message}");
                Debug.WriteLine($"[FORGOT PASSWORD] Matricula enviada: {Matricula}");
                Debug.WriteLine($"[FORGOT PASSWORD] Response: {JsonSerializer.Serialize(response)}");

                if (response?.Success == true)
                {
                    ShowSuccessMessage = true;
                    Mensaje = $"Se ha enviado una clave temporal a: {response.Data?.Correo}\n\nRevisa tu email para la contrasena temporal.";
                    Debug.WriteLine($"[FORGOT PASSWORD VM] Exito: {response.Message}");

                    // Limpiar el campo después de 2 segundos
                    await Task.Delay(2000);
                    Matricula = string.Empty;
                }
                else
                {
                    ErrorMessage = response?.Message ?? "Error al solicitar el restablecimiento";
                    Debug.WriteLine($"[FORGOT PASSWORD VM] Error: {ErrorMessage}");
                }
            }
            catch (HttpRequestException ex)
            {
                ErrorMessage = ex.Message;
                Debug.WriteLine($"[ERROR HTTP] {ex.Message}");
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

        private void ExecuteVoltarLogin()
        {
            try
            {
                if (Application.Current?.MainPage is NavigationPage navPage)
                {
                    navPage.PopAsync();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR VOLVER LOGIN] {ex.Message}");
            }
        }
    }
}