using System;
using System.Diagnostics;
using System.Windows.Input;
using AppMoviles.Models;
using AppMoviles.Services;
using AppMoviles.Views;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AppMoviles.ViewModels
{
    public partial class NoticiaDetalleViewModel : ObservableObject
    {
        private readonly NoticiaService _noticiaService = new();
        private Command _cargarDetalleCommand;
        private Command _volverCommand;
        private Command _abrirLinkCommand;
        private int _noticiaId;
        private string _linkNoticia = string.Empty;

        [ObservableProperty]
        private NoticiaDetalle noticia;

        [ObservableProperty]
        private bool isLoading = false;

        [ObservableProperty]
        private string errorMessage = string.Empty;

        public ICommand CargarDetalleCommand => _cargarDetalleCommand;
        public ICommand VolverCommand => _volverCommand;
        public ICommand AbrirLinkCommand => _abrirLinkCommand;

        public NoticiaDetalleViewModel(int noticiaId, string linkNoticia = "")
        {
            _noticiaId = noticiaId;
            _linkNoticia = linkNoticia;
            
            // Inicializar comandos
            _cargarDetalleCommand = new Command(ExecuteCargarDetalle);
            _volverCommand = new Command(ExecuteVolver);
            _abrirLinkCommand = new Command(ExecuteAbrirLink, CanExecuteAbrirLink);
        }

        private bool CanExecuteAbrirLink()
        {
            return !string.IsNullOrEmpty(Noticia?.Link ?? _linkNoticia);
        }

        private async void ExecuteCargarDetalle()
        {
            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                Debug.WriteLine($"[NOTICIA DETALLE VM] Cargando detalle de noticia {_noticiaId}...");

                var response = await _noticiaService.GetNoticiaDetalle(_noticiaId);

                if (response?.Success == true && response.Data != null)
                {
                    Noticia = response.Data;
                    _linkNoticia = response.Data.Link;
                    Debug.WriteLine($"[NOTICIA DETALLE VM] Noticia cargada: {Noticia.Titulo}");
                    
                    // Actualizar estado del comando
                    if (_abrirLinkCommand is Command cmd)
                    {
                        cmd.ChangeCanExecute();
                    }
                }
                else
                {
                    ErrorMessage = response?.Message ?? "No se pudo cargar la noticia";
                    Debug.WriteLine($"[NOTICIA DETALLE VM] Error: {ErrorMessage}");
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error: {ex.Message}";
                Debug.WriteLine($"[ERROR NOTICIA DETALLE] {ex.Message}");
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
                Debug.WriteLine("[NOTICIA DETALLE VM] Volviendo...");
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

        private async void ExecuteAbrirLink()
        {
            try
            {
                // Obtener el link disponible (prioridad: Noticia.Link > _linkNoticia)
                string linkAAbrir = Noticia?.Link ?? _linkNoticia;

                if (string.IsNullOrWhiteSpace(linkAAbrir))
                {
                    Debug.WriteLine("[NOTICIA DETALLE VM] Link vacio - No se puede abrir");
                    await Application.Current?.MainPage?.DisplayAlert("Advertencia", "No hay link disponible para esta noticia", "OK");
                    return;
                }

                Debug.WriteLine($"[NOTICIA DETALLE VM] Abriendo link: {linkAAbrir}");

                // Validar que sea una URL válida
                if (!linkAAbrir.StartsWith("http://") && !linkAAbrir.StartsWith("https://"))
                {
                    linkAAbrir = "https://" + linkAAbrir;
                    Debug.WriteLine($"[NOTICIA DETALLE VM] URL corregida: {linkAAbrir}");
                }

                await Browser.Default.OpenAsync(new Uri(linkAAbrir), BrowserLaunchMode.External);
                Debug.WriteLine("[NOTICIA DETALLE VM] Link abierto exitosamente");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR ABRIR LINK] {ex.Message}");
                await Application.Current?.MainPage?.DisplayAlert("Error", $"No se pudo abrir el link: {ex.Message}", "OK");
            }
        }

        public void IniciarCarga()
        {
            CargarDetalleCommand.Execute(null);
        }
    }
}