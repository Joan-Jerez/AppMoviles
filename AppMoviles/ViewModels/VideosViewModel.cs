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
    public partial class VideosViewModel : ObservableObject
    {
        private readonly VideoService _videoService = new();
        private Command _cargarVideosCommand;
        private Command _volverCommand;
        private Command<Video> _reproducirVideoCommand;

        [ObservableProperty]
        private ObservableCollection<Video> videos = new();

        [ObservableProperty]
        private bool isLoading = false;

        [ObservableProperty]
        private string errorMessage = string.Empty;

        [ObservableProperty]
        private bool sinVideos = false;

        public ICommand CargarVideosCommand => _cargarVideosCommand;
        public ICommand VolverCommand => _volverCommand;
        public ICommand ReproducirVideoCommand => _reproducirVideoCommand;

        public VideosViewModel()
        {
            _cargarVideosCommand = new Command(ExecuteCargarVideos);
            _volverCommand = new Command(ExecuteVolver);
            _reproducirVideoCommand = new Command<Video>(ExecuteReproducirVideo);
        }

        private async void ExecuteCargarVideos()
        {
            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;
                SinVideos = false;

                Debug.WriteLine("[VIDEOS VM] Cargando videos...");

                var response = await _videoService.GetVideos();

                if (response?.Success == true && response.Data?.Count > 0)
                {
                    Videos.Clear();
                    foreach (var video in response.Data)
                    {
                        Videos.Add(video);
                    }
                    Debug.WriteLine($"[VIDEOS VM] {Videos.Count} videos cargados");
                }
                else
                {
                    SinVideos = true;
                    ErrorMessage = response?.Message ?? "No hay videos disponibles";
                    Debug.WriteLine($"[VIDEOS VM] Sin videos: {ErrorMessage}");
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error cargando videos: {ex.Message}";
                SinVideos = true;
                Debug.WriteLine($"[ERROR VIDEOS] {ex.Message}");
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
                Debug.WriteLine("[VIDEOS VM] Volviendo...");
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

        private void ExecuteReproducirVideo(Video video)
        {
            try
            {
                if (video == null || string.IsNullOrEmpty(video.Url))
                {
                    Debug.WriteLine("[VIDEOS VM] Video URL vacía");
                    return;
                }

                Debug.WriteLine($"[VIDEOS VM] Reproduciendo: {video.Url}");
                
                // Abrir URL de YouTube en el navegador
                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    await Browser.Default.OpenAsync(new Uri(video.Url), BrowserLaunchMode.External);
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR REPRODUCIR VIDEO] {ex.Message}");
            }
        }
    }
}