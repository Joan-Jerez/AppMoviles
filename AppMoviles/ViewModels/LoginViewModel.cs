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
    public partial class LoginViewModel : ObservableObject
    {
        private readonly AuthService _authService = new();
        private Command _loginCommand;
        private Command _goRegisterCommand;
        private Command _forgotPasswordCommand;

        [ObservableProperty]
        private string matricula = string.Empty;

        [ObservableProperty]
        private string contrasena = string.Empty;

        [ObservableProperty]
        private string errorMessage = string.Empty;

        [ObservableProperty]
        private bool isLoading = false;

        public LoginViewModel()
        {
            _loginCommand = new Command(ExecuteLogin, CanExecuteLogin);
            _goRegisterCommand = new Command(ExecuteGoRegister);
            _forgotPasswordCommand = new Command(ExecuteForgotPassword);

            // Suscribirse a cambios de propiedades para re-evaluar el comando
            PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(Matricula) || 
                    e.PropertyName == nameof(Contrasena) || 
                    e.PropertyName == nameof(IsLoading))
                {
                    _loginCommand.ChangeCanExecute();
                    Debug.WriteLine($"[LOGIN VM] PropertyChanged: {e.PropertyName}, CanExecute: {CanExecuteLogin()}");
                }
            };
        }

        public ICommand LoginCommand => _loginCommand;
        public ICommand GoRegisterCommand => _goRegisterCommand;
        public ICommand ForgotPasswordCommand => _forgotPasswordCommand;

        private bool CanExecuteLogin()
        {
            bool canExecute = !IsLoading && 
                             !string.IsNullOrWhiteSpace(Matricula) && 
                             !string.IsNullOrWhiteSpace(Contrasena);
            Debug.WriteLine($"[LOGIN VM] CanExecuteLogin - IsLoading: {IsLoading}, Matricula: {Matricula}, Contrasena: {(string.IsNullOrWhiteSpace(Contrasena) ? "vacia" : "***")}, Result: {canExecute}");
            return canExecute;
        }

        private async void ExecuteLogin()
        {
            try
            {
                ErrorMessage = string.Empty;
                IsLoading = true;

                Debug.WriteLine("[LOGIN VM] Iniciando login...");
                Debug.WriteLine($"[LOGIN VM] Matricula: {Matricula}");

                if (string.IsNullOrWhiteSpace(Matricula) || string.IsNullOrWhiteSpace(Contrasena))
                {
                    ErrorMessage = "Matricula y contrasena son requeridas";
                    Debug.WriteLine("[LOGIN VM] Error: Campos vacios");
                    return;
                }

                Debug.WriteLine("[LOGIN VM] Llamando a AuthService.Login()...");
                var response = await _authService.Login(Matricula, Contrasena);

                Debug.WriteLine($"[LOGIN VM] Respuesta - Success: {response?.Success}");

                if (response?.Success == true)
                {
                    Debug.WriteLine("[LOGIN VM] Login exitoso, navegando a HomePage");
                    if (Application.Current != null)
                    {
                        Application.Current.MainPage = new NavigationPage(new HomePage());
                    }
                }
                else
                {
                    ErrorMessage = response?.Message ?? "Error al iniciar sesion";
                    Debug.WriteLine($"[LOGIN VM] Error: {ErrorMessage}");
                }
            }
            catch (HttpRequestException ex)
            {
                ErrorMessage = ex.Message;
                Debug.WriteLine($"[ERROR HTTP LOGIN] {ex.Message}");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error: {ex.Message}";
                Debug.WriteLine($"[ERROR LOGIN] {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void ExecuteGoRegister()
        {
            try
            {
                Debug.WriteLine("[LOGIN VM] Navegando a RegisterPage");
                if (Application.Current?.MainPage is NavigationPage navPage)
                {
                    navPage.PushAsync(new RegisterPage());
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR GO REGISTER] {ex.Message}");
            }
        }

        private void ExecuteForgotPassword()
        {
            try
            {
                Debug.WriteLine("[LOGIN VM] Navegando a ForgotPasswordPage");
                if (Application.Current?.MainPage is NavigationPage navPage)
                {
                    navPage.PushAsync(new ForgotPasswordPage());
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR FORGOT PASSWORD] {ex.Message}");
            }
        }
    }
}
