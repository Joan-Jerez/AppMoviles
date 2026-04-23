using System;
using System.Diagnostics;
using System.Threading.Tasks;
using AppMoviles.Models;

namespace AppMoviles.Services
{
    public class VideoService : ApiService
    {
        /// <summary>
        /// Obtiene la lista de videos de cuidado y mantenimiento vehicular
        /// </summary>
        public async Task<VideoResponse> GetVideos()
        {
            try
            {
                Debug.WriteLine("[GET VIDEOS] Iniciando...");
                var response = await GetAsync<VideoResponse>("/videos", auth: true);
                Debug.WriteLine($"[GET VIDEOS] Success: {response?.Success}, Count: {response?.Data?.Count}");
                return response;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR GET VIDEOS] {ex.Message}");
                throw;
            }
        }
    }
}
