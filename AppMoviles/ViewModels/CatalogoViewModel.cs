using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Input;
using AppMoviles.Models;
using AppMoviles.Services;
using AppMoviles.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppMoviles.ViewModels
{
    public partial class CatalogoViewModel : ObservableObject
    {
        private readonly CatalogoService _catalogoService;

        [ObservableProperty]
        private ObservableCollection<Vehiculo> vehiculos = new();

        [ObservableProperty]
        private bool isLoading;

        [ObservableProperty]
        private bool sinVehiculos;

        [ObservableProperty]
        private string errorMessage = string.Empty;

        [ObservableProperty]
        private string marcaFiltro = string.Empty;

        [ObservableProperty]
        private string modeloFiltro = string.Empty;

        [ObservableProperty]
        private int anioFiltro;

        [ObservableProperty]
        private decimal precioMinFiltro;

        [ObservableProperty]
        private decimal precioMaxFiltro;

        [ObservableProperty]
        private int paginaActual = 1;

        [ObservableProperty]
        private int totalRegistros;

        [ObservableProperty]
        private int registrosPorPagina = 10;

        private ICommand _cargarCatalogoCommand;
        private ICommand _limpiarFiltrosCommand;
        private ICommand _irDetalleCommand;
        private ICommand _volverCommand;
        private ICommand _siguientePaginaCommand;
        private ICommand _paginaAnteriorCommand;

        public ICommand CargarCatalogoCommand => _cargarCatalogoCommand;
        public ICommand LimpiarFiltrosCommand => _limpiarFiltrosCommand;
        public ICommand IrDetalleCommand => _irDetalleCommand;
        public ICommand VolverCommand => _volverCommand;
        public ICommand SiguientePaginaCommand => _siguientePaginaCommand;
        public ICommand PaginaAnteriorCommand => _paginaAnteriorCommand;

        public CatalogoViewModel()
        {
            _catalogoService = new CatalogoService();

            _cargarCatalogoCommand = new Command(ExecuteCargarCatalogo);
            _limpiarFiltrosCommand = new Command(ExecuteLimpiarFiltros);
            _irDetalleCommand = new Command<Vehiculo>(ExecuteIrDetalle);
            _volverCommand = new Command(ExecuteVolver);
            _siguientePaginaCommand = new Command(ExecuteSiguientePagina);
            _paginaAnteriorCommand = new Command(ExecutePaginaAnterior);

            // Cargar catálogo al inicializar
            MainThread.BeginInvokeOnMainThread(ExecuteCargarCatalogo);
        }

        private async void ExecuteCargarCatalogo()
        {
            try
            {
                IsLoading = true;
                SinVehiculos = false;
                ErrorMessage = string.Empty;

                Debug.WriteLine("[CATALOGO VM] Cargando catálogo...");

                var parametros = new CatalogoBusquedaParams
                {
                    Marca = string.IsNullOrEmpty(MarcaFiltro) ? null : MarcaFiltro,
                    Modelo = string.IsNullOrEmpty(ModeloFiltro) ? null : ModeloFiltro,
                    Anio = AnioFiltro > 0 ? AnioFiltro : null,
                    PrecioMin = PrecioMinFiltro > 0 ? PrecioMinFiltro : null,
                    PrecioMax = PrecioMaxFiltro > 0 ? PrecioMaxFiltro : null,
                    Page = PaginaActual,
                    Limit = RegistrosPorPagina
                };

                var response = await _catalogoService.GetCatalogo(parametros);

                if (response?.Success == true && response.Data?.Count > 0)
                {
                    Vehiculos.Clear();
                    foreach (var vehiculo in response.Data)
                    {
                        Vehiculos.Add(vehiculo);
                    }

                    TotalRegistros = response.Total;
                    Debug.WriteLine($"[CATALOGO VM] Catálogo cargado: {Vehiculos.Count} vehículos, Total: {TotalRegistros}");
                }
                else
                {
                    Vehiculos.Clear();
                    ErrorMessage = response?.Data?.Count == 0 
                        ? "No hay vehículos disponibles con los filtros seleccionados" 
                        : "Error al cargar el catálogo";
                    SinVehiculos = true;
                    Debug.WriteLine($"[CATALOGO VM] Sin vehículos: {ErrorMessage}");
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error cargando catálogo: {ex.Message}";
                SinVehiculos = true;
                Debug.WriteLine($"[ERROR CATALOGO] {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void ExecuteLimpiarFiltros()
        {
            try
            {
                Debug.WriteLine("[CATALOGO VM] Limpiando filtros...");
                MarcaFiltro = string.Empty;
                ModeloFiltro = string.Empty;
                AnioFiltro = 0;
                PrecioMinFiltro = 0;
                PrecioMaxFiltro = 0;
                PaginaActual = 1;

                ExecuteCargarCatalogo();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR LIMPIAR FILTROS] {ex.Message}");
            }
        }

        private void ExecuteIrDetalle(Vehiculo vehiculo)
        {
            try
            {
                if (vehiculo == null || vehiculo.Id <= 0)
                {
                    Debug.WriteLine("[CATALOGO VM] Vehículo inválido");
                    return;
                }

                Debug.WriteLine($"[CATALOGO VM] Navegando a detalle: {vehiculo.Id} - {vehiculo.Marca} {vehiculo.Modelo}");

                if (Application.Current?.MainPage is NavigationPage navPage)
                {
                    navPage.PushAsync(new CatalogoDetallePage(vehiculo.Id));
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR IR DETALLE] {ex.Message}");
            }
        }

        private void ExecuteVolver()
        {
            try
            {
                Debug.WriteLine("[CATALOGO VM] Volviendo...");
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

        private void ExecuteSiguientePagina()
        {
            try
            {
                if (PaginaActual * RegistrosPorPagina < TotalRegistros)
                {
                    PaginaActual++;
                    ExecuteCargarCatalogo();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR SIGUIENTE PAGINA] {ex.Message}");
            }
        }

        private void ExecutePaginaAnterior()
        {
            try
            {
                if (PaginaActual > 1)
                {
                    PaginaActual--;
                    ExecuteCargarCatalogo();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR PAGINA ANTERIOR] {ex.Message}");
            }
        }
    }
}