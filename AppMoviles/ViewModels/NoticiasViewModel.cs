using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Input;
using AppMoviles.Models;
using AppMoviles.Services;
using AppMoviles.Views;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AppMoviles.ViewModels
{
    public partial class NoticiasViewModel : ObservableObject
    {
        private readonly NoticiaService _noticiaService = new();
        private Command _cargarNoticiasCommand;
        private Command _volverCommand;
        private Command<Noticia> _verDetalleCommand;

        [ObservableProperty]
        private ObservableCollection<Noticia> noticias = new();

        [ObservableProperty]
        private bool isLoading = false;

        [ObservableProperty]
        private string errorMessage = string.Empty;

        [ObservableProperty]
        private bool sinNoticias = false;

        public ICommand CargarNoticiasCommand => _cargarNoticiasCommand;
        public ICommand VolverCommand => _volverCommand;
        public ICommand VerDetalleCommand => _verDetalleCommand;

        public NoticiasViewModel()
        {
            _cargarNoticiasCommand = new Command(ExecuteCargarNoticias);
            _volverCommand = new Command(ExecuteVolver);
            _verDetalleCommand = new Command<Noticia>(ExecuteVerDetalle);
        }

        private async void ExecuteCargarNoticias()
        {
            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;
                SinNoticias = false;

                Debug.WriteLine("[NOTICIAS VM] Cargando noticias...");

                var response = await _noticiaService.GetNoticias();

                if (response?.Success == true && response.Data?.Count > 0)
                {
                    Noticias.Clear();
                    foreach (var noticia in response.Data)
                    {
                        Noticias.Add(noticia);
                    }
                    Debug.WriteLine($"[NOTICIAS VM] {Noticias.Count} noticias cargadas");
                }
                else
                {
                    SinNoticias = true;
                    ErrorMessage = response?.Message ?? "No hay noticias disponibles";
                    Debug.WriteLine($"[NOTICIAS VM] Sin noticias: {ErrorMessage}");
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error cargando noticias: {ex.Message}";
                SinNoticias = true;
                Debug.WriteLine($"[ERROR NOTICIAS] {ex.Message}");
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
                Debug.WriteLine("[NOTICIAS VM] Volviendo...");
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

        private void ExecuteVerDetalle(Noticia noticia)
        {
            try
            {
                if (noticia == null)
                {
                    Debug.WriteLine("[NOTICIAS VM] Noticia nula");
                    return;
                }

                Debug.WriteLine($"[NOTICIAS VM] Ver detalle de noticia: {noticia.Id}");
                
                if (Application.Current?.MainPage is NavigationPage navPage)
                {
                    navPage.PushAsync(new NoticiaDetallePage(noticia.Id, noticia.Link));
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR VER DETALLE] {ex.Message}");
            }
        }
    }
}