namespace AppMoviles.Models
{
    /// <summary>
    /// Vehículo del catálogo
    /// </summary>
    public class Vehiculo
    {
        public int Id { get; set; }
        public string? Marca { get; set; }
        public string? Modelo { get; set; }
        public int Anio { get; set; }
        public decimal Precio { get; set; }
        public string? DescripcionCorta { get; set; }
        public string? ImagenUrl { get; set; }
    }

    /// <summary>
    /// Respuesta del listado de catálogo con paginación
    /// </summary>
    public class CatalogoResponse
    {
        public bool Success { get; set; }
        public List<Vehiculo>? Data { get; set; }
        public int Page { get; set; }
        public int Limit { get; set; }
        public int Total { get; set; }
    }

    /// <summary>
    /// Especificaciones del vehículo (dinámicas)
    /// </summary>
    public class Especificaciones
    {
        public Dictionary<string, object>? Valores { get; set; }

        public Especificaciones()
        {
            Valores = new Dictionary<string, object>();
        }
    }

    /// <summary>
    /// Detalle completo de un vehículo
    /// </summary>
    public class VehiculoDetalle
    {
        public int Id { get; set; }
        public string? Marca { get; set; }
        public string? Modelo { get; set; }
        public int Anio { get; set; }
        public decimal Precio { get; set; }
        public List<string>? Imagenes { get; set; }
        public string? Descripcion { get; set; }
        public Dictionary<string, object>? Especificaciones { get; set; }
    }

    /// <summary>
    /// Respuesta del detalle de vehículo
    /// </summary>
    public class VehiculoDetalleResponse
    {
        public bool Success { get; set; }
        public VehiculoDetalle? Data { get; set; }
        public string? Message { get; set; }
    }

    /// <summary>
    /// Parámetros de búsqueda del catálogo
    /// </summary>
    public class CatalogoBusquedaParams
    {
        public string? Marca { get; set; }
        public string? Modelo { get; set; }
        public int? Anio { get; set; }
        public decimal? PrecioMin { get; set; }
        public decimal? PrecioMax { get; set; }
        public int Page { get; set; } = 1;
        public int Limit { get; set; } = 10;
    }
}