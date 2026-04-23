using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Input;
using AppMoviles.Models;
using AppMoviles.Services;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AppMoviles.ViewModels
{
    public partial class CatalogoDetalleViewModel : ObservableObject
    {
        private readonly CatalogoService _catalogoService;
        private readonly int _vehiculoId;

        [ObservableProperty]
        private VehiculoDetalle vehiculo = new();

        [ObservableProperty]
        private bool isLoading;

        [ObservableProperty]
        private string errorMessage = string.Empty;

        [ObservableProperty]
        private bool tieneError;

        [ObservableProperty]
        private ObservableCollection<string> imagenes = new();

        private ICommand _cargarDetalleCommand;
        private ICommand _volverCommand;

        public ICommand CargarDetalleCommand => _cargarDetalleCommand;
        public ICommand VolverCommand => _volverCommand;

        public CatalogoDetalleViewModel(int vehiculoId)
        {
            _vehiculoId = vehiculoId;
            _catalogoService = new CatalogoService();

            _cargarDetalleCommand = new Command(ExecuteCargarDetalle);
            _volverCommand = new Command(ExecuteVolver);

            MainThread.BeginInvokeOnMainThread(ExecuteCargarDetalle);
        }

        private async void ExecuteCargarDetalle()
        {
            try
            {
                IsLoading = true;
                TieneError = false;
                ErrorMessage = string.Empty;

                Debug.WriteLine($"[CATALOGO DETALLE VM] Cargando detalle de vehículo ID: {_vehiculoId}");

                var response = await _catalogoService.GetVehiculoDetalle(_vehiculoId);

                if (response?.Success == true && response.Data != null)
                {
                    Vehiculo = response.Data;

                    Imagenes.Clear();
                    if (response.Data.Imagenes?.Count > 0)
                    {
                        foreach (var imagen in response.Data.Imagenes)
                        {
                            Imagenes.Add(imagen);
                        }
                    }

                    Debug.WriteLine($"[CATALOGO DETALLE VM] Detalle cargado: {Vehiculo.Marca} {Vehiculo.Modelo}");
                }
                else
                {
                    TieneError = true;
                    ErrorMessage = response?.Message ?? "Vehículo no encontrado";
                    Debug.WriteLine($"[CATALOGO DETALLE VM] Error: {ErrorMessage}");
                }
            }
            catch (Exception ex)
            {
                TieneError = true;
                ErrorMessage = $"Error cargando detalle: {ex.Message}";
                Debug.WriteLine($"[ERROR CATALOGO DETALLE] {ex.Message}");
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
                Debug.WriteLine("[CATALOGO DETALLE VM] Volviendo...");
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