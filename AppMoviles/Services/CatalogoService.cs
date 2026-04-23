using System;
using System.Diagnostics;
using System.Threading.Tasks;
using AppMoviles.Models;

namespace AppMoviles.Services
{
    public class CatalogoService : ApiService
    {
        /// <summary>
        /// Obtiene el listado de vehículos del catálogo con filtros opcionales
        /// </summary>
        public async Task<CatalogoResponse> GetCatalogo(CatalogoBusquedaParams? parametros = null)
        {
            try
            {
                parametros ??= new CatalogoBusquedaParams();

                var queryParams = BuildQueryString(parametros);
                var endpoint = $"/catalogo?{queryParams}";

                Debug.WriteLine($"[GET CATALOGO] Endpoint: {endpoint}");
                var response = await GetAsync<CatalogoResponse>(endpoint, auth: true);

                Debug.WriteLine($"[GET CATALOGO] Success: {response?.Success}, Total: {response?.Total}");
                return response;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR GET CATALOGO] {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Obtiene el detalle completo de un vehículo
        /// </summary>
        public async Task<VehiculoDetalleResponse> GetVehiculoDetalle(int id)
        {
            try
            {
                Debug.WriteLine($"[GET VEHICULO DETALLE] ID: {id}");
                var response = await GetAsync<VehiculoDetalleResponse>($"/catalogo/detalle?id={id}", auth: true);

                Debug.WriteLine($"[GET VEHICULO DETALLE] Success: {response?.Success}");
                return response;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR GET VEHICULO DETALLE] {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Construye la cadena de query parameters
        /// </summary>
        private string BuildQueryString(CatalogoBusquedaParams parametros)
        {
            var queryParams = new List<string>();

            if (!string.IsNullOrEmpty(parametros.Marca))
                queryParams.Add($"marca={Uri.EscapeDataString(parametros.Marca)}");

            if (!string.IsNullOrEmpty(parametros.Modelo))
                queryParams.Add($"modelo={Uri.EscapeDataString(parametros.Modelo)}");

            if (parametros.Anio.HasValue && parametros.Anio > 0)
                queryParams.Add($"anio={parametros.Anio}");

            if (parametros.PrecioMin.HasValue && parametros.PrecioMin > 0)
                queryParams.Add($"precioMin={parametros.PrecioMin}");

            if (parametros.PrecioMax.HasValue && parametros.PrecioMax > 0)
                queryParams.Add($"precioMax={parametros.PrecioMax}");

            queryParams.Add($"page={parametros.Page}");
            queryParams.Add($"limit={parametros.Limit}");

            return string.Join("&", queryParams);
        }
    }
}