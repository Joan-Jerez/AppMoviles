using System;
using System.Diagnostics;
using System.Net.Http;
using System.Windows.Input;
using AppMoviles.Helpers;
using AppMoviles.Models;
using AppMoviles.Services;
using AppMoviles.Views;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AppMoviles.ViewModels
{
    public partial class ProfileViewModel : ObservableObject
    {
        private readonly ProfileService _profileService = new();
        private Command _cargarPerfilCommand;
        private Command _cambiarFotoCommand;
        private Command _cambiarClaveCommand;
        private Command _salirCommand;

        [ObservableProperty]
        private string nombre = string.Empty;

        [ObservableProperty]
        private string apellido = string.Empty;

        [ObservableProperty]
        private string correo = string.Empty;

        [ObservableProperty]
        private string matricula = string.Empty;

        [ObservableProperty]
        private string fotoUrl = string.Empty;

        [ObservableProperty]
        private string errorMessage = string.Empty;

        [ObservableProperty]
        private bool isLoading = false;

        public ICommand CargarPerfilCommand => _cargarPerfilCommand;
        public ICommand CambiarFotoCommand => _cambiarFotoCommand;
        public ICommand CambiarClaveCommand => _cambiarClaveCommand;
        public ICommand SalirCommand => _salirCommand;

        public ProfileViewModel()
        {
            _cargarPerfilCommand = new Command(ExecuteCargarPerfil);
            _cambiarFotoCommand = new Command(ExecuteCambiarFoto);
            _cambiarClaveCommand = new Command(ExecuteCambiarClave);
            _salirCommand = new Command(ExecuteSalir);
        }

        private async void ExecuteCargarPerfil()
        {
            try
            {
                ErrorMessage = string.Empty;
                IsLoading = true;

                Debug.WriteLine("[PROFILE VM] Cargando perfil...");
                var response = await _profileService.GetPerfil();

                Debug.WriteLine($"[PROFILE VM] Success: {response?.Success}");

                if (response?.Success == true && response.Data != null)
                {
                    Nombre = response.Data.Nombre ?? string.Empty;
                    Apellido = response.Data.Apellido ?? string.Empty;
                    Correo = response.Data.Correo ?? string.Empty;
                    Matricula = response.Data.Matricula ?? string.Empty;
                    FotoUrl = response.Data.FotoUrl ?? string.Empty;

                    Debug.WriteLine($"[PROFILE VM] Perfil cargado: {Nombre} {Apellido}");
                }
                else
                {
                    ErrorMessage = response?.Message ?? "Error al cargar el perfil";
                    Debug.WriteLine($"[PROFILE VM] Error: {ErrorMessage}");
                }
            }
            catch (HttpRequestException ex)
            {
                ErrorMessage = ex.Message;
                Debug.WriteLine($"[ERROR HTTP PERFIL] {ex.Message}");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error: {ex.Message}";
                Debug.WriteLine($"[ERROR PERFIL] {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async void ExecuteCambiarFoto()
        {
            try
            {
                Debug.WriteLine("[PROFILE VM] Seleccionando foto...");

                var result = await FilePicker.PickAsync(new PickOptions
                {
                    PickerTitle = "Selecciona una foto",
                    FileTypes = FilePickerFileType.Images
                });

                if (result == null)
                {
                    Debug.WriteLine("[PROFILE VM] Selección cancelada");
                    return;
                }

                Debug.WriteLine($"[PROFILE VM] Foto seleccionada: {result.FullPath}");
                IsLoading = true;
                ErrorMessage = string.Empty;

                var response = await _profileService.SubirFotoPerfil(result.FullPath);

                Debug.WriteLine($"[PROFILE VM] Respuesta subida: {response?.Success}");

                if (response?.Success == true)
                {
                    ErrorMessage = "Foto actualizada correctamente";
                    Debug.WriteLine("[PROFILE VM] Foto subida exitosamente");

                    // Recargar perfil para obtener la nueva foto
                    ExecuteCargarPerfil();
                }
                else
                {
                    ErrorMessage = response?.Message ?? "Error al subir la foto";
                    Debug.WriteLine($"[PROFILE VM] Error: {ErrorMessage}");
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error: {ex.Message}";
                Debug.WriteLine($"[ERROR CAMBIAR FOTO] {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void ExecuteCambiarClave()
        {
            try
            {
                Debug.WriteLine("[PROFILE VM] Navegando a ChangePasswordPage");
                if (Application.Current?.MainPage is NavigationPage navPage)
                {
                    navPage.PushAsync(new ChangePasswordPage());
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR CAMBIAR CLAVE] {ex.Message}");
            }
        }

        private void ExecuteSalir()
        {
            try
            {
                Debug.WriteLine("[PROFILE VM] Cerrando sesión");
                TokenStorage.Clear();
                if (Application.Current != null)
                {
                    Application.Current.MainPage = new NavigationPage(new LoginPage());
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR SALIR] {ex.Message}");
            }
        }
    }
}