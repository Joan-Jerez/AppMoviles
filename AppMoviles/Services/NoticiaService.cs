using System;
using System.Diagnostics;
using System.Threading.Tasks;
using AppMoviles.Models;

namespace AppMoviles.Services
{
    public class NoticiaService : ApiService
    {
        /// <summary>
        /// Obtiene las últimas 10 noticias de vehículos
        /// </summary>
        public async Task<NoticiasResponse> GetNoticias()
        {
            try
            {
                Debug.WriteLine("[GET NOTICIAS] Iniciando...");
                var response = await GetAsync<NoticiasResponse>("/noticias", auth: true);
                Debug.WriteLine($"[GET NOTICIAS] Success: {response?.Success}, Count: {response?.Data?.Count}");
                return response;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR GET NOTICIAS] {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Obtiene el detalle completo de una noticia
        /// </summary>
        public async Task<NoticiaDetalleResponse> GetNoticiaDetalle(int id)
        {
            try
            {
                Debug.WriteLine($"[GET NOTICIA DETALLE] ID: {id}");
                var response = await GetAsync<NoticiaDetalleResponse>($"/noticias/detalle?id={id}", auth: true);
                Debug.WriteLine($"[GET NOTICIA DETALLE] Success: {response?.Success}");
                return response;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR GET NOTICIA DETALLE] {ex.Message}");
                throw;
            }
        }
    }
}