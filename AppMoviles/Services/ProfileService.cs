using System;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text.Json;
using AppMoviles.Helpers;
using AppMoviles.Models;

namespace AppMoviles.Services
{
    public class ProfileService : ApiService
    {
        /// <summary>
        /// Obtiene el perfil del usuario autenticado
        /// </summary>
        public async Task<ApiResponse<UsuarioData>> GetPerfil()
        {
            try
            {
                Debug.WriteLine("[GET PERFIL] Iniciando...");
                var response = await GetAsync<ApiResponse<UsuarioData>>("/perfil", auth: true);
                Debug.WriteLine($"[GET PERFIL] Success: {response?.Success}");
                return response;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR GET PERFIL] {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Sube la foto de perfil del usuario
        /// </summary>
        public async Task<ApiResponse<object>> SubirFotoPerfil(string fotoPath)
        {
            try
            {
                Debug.WriteLine($"[SUBIR FOTO] Ruta: {fotoPath}");

                if (!File.Exists(fotoPath))
                {
                    throw new FileNotFoundException($"Archivo no encontrado: {fotoPath}");
                }

                var token = TokenStorage.GetToken();
                if (string.IsNullOrEmpty(token))
                {
                    throw new UnauthorizedAccessException("No hay token disponible");
                }

                using (var form = new MultipartFormDataContent())
                {
                    var fileContent = new StreamContent(File.OpenRead(fotoPath));
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
                    form.Add(fileContent, "foto", Path.GetFileName(fotoPath));
                    form.Add(new StringContent("{}"), "datax");

                    var client = new HttpClient();
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    client.Timeout = TimeSpan.FromSeconds(30);

                    var url = $"https://taller-itla.ia3x.com/api/perfil/foto";
                    var response = await client.PostAsync(url, form);
                    var responseContent = await response.Content.ReadAsStringAsync();

                    Debug.WriteLine($"[SUBIR FOTO] Status: {response.StatusCode}");
                    Debug.WriteLine($"[SUBIR FOTO] Response: {responseContent}");

                    if (!response.IsSuccessStatusCode)
                    {
                        throw new HttpRequestException($"Error {response.StatusCode}: {responseContent}");
                    }

                    var result = JsonSerializer.Deserialize<ApiResponse<object>>(responseContent,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    return result;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR SUBIR FOTO] {ex.Message}");
                throw;
            }
        }
    }
}
