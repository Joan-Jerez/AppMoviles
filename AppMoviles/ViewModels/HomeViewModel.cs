using System;
using System.Diagnostics;
using System.Windows.Input;
using AppMoviles.Helpers;
using AppMoviles.Services;
using AppMoviles.Views;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AppMoviles.ViewModels
{
    public partial class HomeViewModel : ObservableObject
    {
        private readonly ProfileService _profileService = new();
        private Command _cargarPerfilCommand;
        private Command _irPerfilCommand;
        private Command _irVehiculosCommand;
        private Command _irTrackingCommand;
        private Command _irMantenimientosCommand;
        private Command _irCombustibleCommand;
        private Command _irGomasCommand;
        private Command _irGastosCommand;
        private Command _irIngresosCommand;
        private Command _irNoticiasCommand;
        private Command _irForoCommand;
        private Command _irVideosCommand;
        private Command _irCatalogoCommand;
        private Command _volverInicioCommand;
        private Command _cerrarSesionCommand;

        [ObservableProperty]
        private string nombre = string.Empty;

        [ObservableProperty]
        private string correo = string.Empty;

        [ObservableProperty]
        private string fotoUrl = string.Empty;

        [ObservableProperty]
        private bool isLoading = false;

        public ICommand CargarPerfilCommand => _cargarPerfilCommand;
        public ICommand IrPerfilCommand => _irPerfilCommand;
        public ICommand IrVehiculosCommand => _irVehiculosCommand;
        public ICommand IrTrackingCommand => _irTrackingCommand;
        public ICommand IrMantenimientosCommand => _irMantenimientosCommand;
        public ICommand IrCombustibleCommand => _irCombustibleCommand;
        public ICommand IrGomasCommand => _irGomasCommand;
        public ICommand IrGastosCommand => _irGastosCommand;
        public ICommand IrIngresosCommand => _irIngresosCommand;
        public ICommand IrNoticiasCommand => _irNoticiasCommand;
        public ICommand IrForoCommand => _irForoCommand;
        public ICommand IrVideosCommand => _irVideosCommand;
        public ICommand IrCatalogoCommand => _irCatalogoCommand;
        public ICommand VolverInicioCommand => _volverInicioCommand;
        public ICommand CerrarSesionCommand => _cerrarSesionCommand;

        public HomeViewModel()
        {
            _cargarPerfilCommand = new Command(ExecuteCargarPerfil);
            _irPerfilCommand = new Command(ExecuteIrPerfil);
            _irVehiculosCommand = new Command(() => ExecuteNavegar("Vehículos"));
            _irTrackingCommand = new Command(() => ExecuteNavegar("Tracking"));
            _irMantenimientosCommand = new Command(() => ExecuteNavegar("Mantenimientos"));
            _irCombustibleCommand = new Command(() => ExecuteNavegar("Combustible"));
            _irGomasCommand = new Command(() => ExecuteNavegar("Gomas"));
            _irGastosCommand = new Command(() => ExecuteNavegar("Gastos"));
            _irIngresosCommand = new Command(() => ExecuteNavegar("Ingresos"));
            _irNoticiasCommand = new Command(() => ExecuteNavegar("Noticias"));
            _irForoCommand = new Command(() => ExecuteNavegar("Foro"));
            _irVideosCommand = new Command(() => ExecuteNavegar("Videos"));
            _irCatalogoCommand = new Command(() => ExecuteNavegar("Catálogo"));
            _volverInicioCommand = new Command(ExecuteVolverInicio);
            _cerrarSesionCommand = new Command(ExecuteCerrarSesion);
        }

        private async void ExecuteCargarPerfil()
        {
            try
            {
                IsLoading = true;
                Debug.WriteLine("[HOME VM] Cargando perfil...");

                var response = await _profileService.GetPerfil();

                if (response?.Success == true && response.Data != null)
                {
                    Nombre = response.Data.Nombre ?? string.Empty;
                    Correo = response.Data.Correo ?? string.Empty;
                    FotoUrl = response.Data.FotoUrl ?? string.Empty;

                    Debug.WriteLine($"[HOME VM] Perfil cargado: {Nombre}");
                }
                else
                {
                    Debug.WriteLine($"[HOME VM] Error cargando perfil: {response?.Message}");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR HOME PERFIL] {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void ExecuteIrPerfil()
        {
            try
            {
                Debug.WriteLine("[HOME VM] Navegando a ProfilePage");
                if (Application.Current?.MainPage is NavigationPage navPage)
                {
                    navPage.PushAsync(new ProfilePage());
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR IR PERFIL] {ex.Message}");
            }
        }

        private void ExecuteNavegar(string seccion)
        {
            try
            {
                Debug.WriteLine($"[HOME VM] Navegando a: {seccion}");
                
                if (seccion == "Videos")
                {
                    if (Application.Current?.MainPage is NavigationPage navPage)
                    {
                        navPage.PushAsync(new VideosPage());
                    }
                    return;
                }

                if (seccion == "Noticias")
                {
                    if (Application.Current?.MainPage is NavigationPage navPage)
                    {
                        navPage.PushAsync(new NoticiasPage());
                    }
                    return;
                }

                if (seccion == "Catálogo")
                {
                    if (Application.Current?.MainPage is NavigationPage navPage)
                    {
                        navPage.PushAsync(new CatalogoPage());
                    }
                    return;
                }

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    Application.Current?.MainPage?.DisplayAlert("Funcionalidad", 
                        $"La sección '{seccion}' estará disponible próximamente", 
                        "OK");
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR NAVEGAR] {ex.Message}");
            }
        }

        private void ExecuteVolverInicio()
        {
            try
            {
                Debug.WriteLine("[HOME VM] Volviendo a inicio");
                if (Application.Current?.MainPage is NavigationPage navPage)
                {
                    navPage.PopToRootAsync();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR VOLVER INICIO] {ex.Message}");
            }
        }

        private void ExecuteCerrarSesion()
        {
            try
            {
                Debug.WriteLine("[HOME VM] Cerrando sesión...");
                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    bool resultado = await Application.Current?.MainPage?.DisplayAlert(
                        "Confirmar",
                        "¿Deseas cerrar sesión?",
                        "Sí",
                        "No");

                    if (resultado)
                    {
                        TokenStorage.Clear();
                        Debug.WriteLine("[HOME VM] Sesión cerrada");
                        if (Application.Current != null)
                        {
                            Application.Current.MainPage = new NavigationPage(new LoginPage());
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR CERRAR SESION] {ex.Message}");
            }
        }
    }
}
