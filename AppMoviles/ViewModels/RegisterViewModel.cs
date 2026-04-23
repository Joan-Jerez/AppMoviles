using System;
using System.Diagnostics;
using System.Net.Http;
using System.Windows.Input;
using AppMoviles.Models;
using AppMoviles.Services;
using AppMoviles.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppMoviles.ViewModels
{
    public partial class RegisterViewModel : ObservableObject
    {
        private readonly AuthService _authService = new();
        private string _tokenFromRegistro = string.Empty;
        private Command _registerCommand;

        [ObservableProperty]
        private string matricula = string.Empty;

        [ObservableProperty]
        private string contrasena = string.Empty;

        [ObservableProperty]
        private string errorMessage = string.Empty;

        [ObservableProperty]
        private bool isLoading = false;

        public ICommand RegisterCommand => _registerCommand;
        public ICommand GoBackCommand { get; private set; }

        public RegisterViewModel()
        {
            _registerCommand = new Command(ExecuteRegister, CanExecuteRegister);
            GoBackCommand = new Command(ExecuteGoBack);

            // Suscribirse a cambios de propiedades
            PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(Matricula) || 
                    e.PropertyName == nameof(Contrasena) || 
                    e.PropertyName == nameof(IsLoading))
                {
                    _registerCommand.ChangeCanExecute();
                    Debug.WriteLine($"[REGISTER VM] PropertyChanged: {e.PropertyName}, CanExecute: {CanExecuteRegister()}");
                }
            };
        }

        private bool CanExecuteRegister()
        {
            bool canExecute = !IsLoading && 
                             !string.IsNullOrWhiteSpace(Matricula) && 
                             !string.IsNullOrWhiteSpace(Contrasena) &&
                             Contrasena.Length >= 6;
            Debug.WriteLine($"[REGISTER VM] CanExecuteRegister - IsLoading: {IsLoading}, Matricula: {Matricula}, Contrasena length: {Contrasena.Length}, Result: {canExecute}");
            return canExecute;
        }

        private async void ExecuteRegister()
        {
            try
            {
                ErrorMessage = string.Empty;
                IsLoading = true;

                Debug.WriteLine("[REGISTER VM] Iniciando registro...");

                if (string.IsNullOrWhiteSpace(Matricula))
                {
                    ErrorMessage = "La matricula es requerida";
                    Debug.WriteLine("[REGISTER VM] Error: Matricula vacia");
                    return;
                }

                if (string.IsNullOrWhiteSpace(Contrasena) || Contrasena.Length < 6)
                {
                    ErrorMessage = "La contrasena debe tener minimo 6 caracteres";
                    Debug.WriteLine("[REGISTER VM] Error: Contrasena invalida");
                    return;
                }

                Debug.WriteLine($"[REGISTER VM] Matricula: {Matricula}");
                Debug.WriteLine($"[REGISTER VM] Contrasena length: {Contrasena.Length}");

                // Paso 1: Registro
                Debug.WriteLine("[REGISTER VM] Paso 1: Llamando a AuthService.Register()...");
                var registroResponse = await _authService.Register(Matricula);

                Debug.WriteLine($"[REGISTER VM] Respuesta registro - Success: {registroResponse?.Success}");
                Debug.WriteLine($"[REGISTER VM] Mensaje: {registroResponse?.Message}");

                if (registroResponse?.Success != true)
                {
                    ErrorMessage = registroResponse?.Message ?? "Error en el registro";
                    Debug.WriteLine($"[REGISTER VM] Error en registro: {ErrorMessage}");
                    return;
                }

                _tokenFromRegistro = registroResponse.Data?.Token ?? string.Empty;
                Debug.WriteLine($"[REGISTER VM] Token recibido: {_tokenFromRegistro.Substring(0, Math.Min(20, _tokenFromRegistro.Length))}...");

                if (string.IsNullOrEmpty(_tokenFromRegistro))
                {
                    ErrorMessage = "No se recibio token de activacion";
                    Debug.WriteLine("[REGISTER VM] Error: Token vacio");
                    return;
                }

                Debug.WriteLine("[REGISTER VM] Registro exitoso, token recibido");

                // Paso 2: Activación
                Debug.WriteLine("[REGISTER VM] Paso 2: Llamando a AuthService.Activate()...");
                var activarResponse = await _authService.Activate(_tokenFromRegistro, Contrasena);

                Debug.WriteLine($"[REGISTER VM] Respuesta activar - Success: {activarResponse?.Success}");
                Debug.WriteLine($"[REGISTER VM] Mensaje: {activarResponse?.Message}");

                if (activarResponse?.Success != true)
                {
                    ErrorMessage = activarResponse?.Message ?? "Error en la activacion";
                    Debug.WriteLine($"[REGISTER VM] Error en activacion: {ErrorMessage}");
                    return;
                }

                Debug.WriteLine("[REGISTER VM] Activacion exitosa, entrando a la app");

                // Navegar a HomePage
                if (Application.Current != null)
                {
                    Debug.WriteLine("[REGISTER VM] Navegando a HomePage");
                    Application.Current.MainPage = new NavigationPage(new HomePage());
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

        private void ExecuteGoBack()
        {
            try
            {
                Debug.WriteLine("[REGISTER VM] Volviendo atras...");
                if (Application.Current?.MainPage is NavigationPage navPage)
                {
                    navPage.PopAsync();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR GO BACK] {ex.Message}");
            }
        }
    }
}
