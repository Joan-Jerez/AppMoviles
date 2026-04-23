using AppMoviles.Helpers;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;

namespace AppMoviles.Services
{
    public class ApiService
    {
        private readonly HttpClient _client;
        private const string BaseUrl = "https://taller-itla.ia3x.com/api";

        public ApiService()
        {
            _client = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(30)
            };
        }

        protected async Task<T> PostAsync<T>(string endpoint, object data, bool auth = false)
        {
            try
            {
                var url = $"{BaseUrl}{endpoint}";
                var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

                Debug.WriteLine($"[POST] URL: {url}");
                Debug.WriteLine($"[POST] Payload: datax={json}");

                var content = new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    { "datax", json }
                });

                var request = new HttpRequestMessage(HttpMethod.Post, url)
                {
                    Content = content
                };

                if (auth)
                {
                    var token = TokenStorage.GetToken();
                    if (!string.IsNullOrEmpty(token))
                    {
                        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                        Debug.WriteLine($"[POST] Token: Bearer {token.Substring(0, Math.Min(20, token.Length))}...");
                    }
                }

                var response = await _client.SendAsync(request);
                var responseContent = await response.Content.ReadAsStringAsync();

                Debug.WriteLine($"[POST] Status: {response.StatusCode}");
                Debug.WriteLine($"[POST] Response: {responseContent}");

                // Si el token expiró, intentar refrescarlo
                if (response.StatusCode == HttpStatusCode.Unauthorized && auth)
                {
                    Debug.WriteLine($"[POST] Token expirado, intentando refrescar...");
                    if (await TryRefreshToken())
                    {
                        // Reintentar la solicitud con el nuevo token
                        var newToken = TokenStorage.GetToken();
                        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", newToken);
                        response = await _client.SendAsync(request);
                        responseContent = await response.Content.ReadAsStringAsync();
                        Debug.WriteLine($"[POST] Reintento Status: {response.StatusCode}");
                    }
                }

                if (!response.IsSuccessStatusCode)
                {
                    var errorMsg = $"HTTP {response.StatusCode}: {responseContent}";
                    Debug.WriteLine($"[ERROR] {errorMsg}");
                    throw new HttpRequestException(errorMsg, null, response.StatusCode);
                }

                var result = JsonSerializer.Deserialize<T>(responseContent,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR] PostAsync: {ex.Message}");
                throw;
            }
        }

        protected async Task<T> GetAsync<T>(string endpoint, bool auth = false)
        {
            try
            {
                var url = $"{BaseUrl}{endpoint}";
                var request = new HttpRequestMessage(HttpMethod.Get, url);

                if (auth)
                {
                    var token = TokenStorage.GetToken();
                    if (!string.IsNullOrEmpty(token))
                    {
                        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                        Debug.WriteLine($"[GET] Token: Bearer {token.Substring(0, Math.Min(20, token.Length))}...");
                    }
                }

                var response = await _client.SendAsync(request);
                var responseContent = await response.Content.ReadAsStringAsync();

                Debug.WriteLine($"[GET] Status: {response.StatusCode}");
                Debug.WriteLine($"[GET] Response: {responseContent}");

                // Si el token expiró, intentar refrescarlo
                if (response.StatusCode == HttpStatusCode.Unauthorized && auth)
                {
                    Debug.WriteLine($"[GET] Token expirado, intentando refrescar...");
                    if (await TryRefreshToken())
                    {
                        // Reintentar la solicitud con el nuevo token
                        var newToken = TokenStorage.GetToken();
                        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", newToken);
                        response = await _client.SendAsync(request);
                        responseContent = await response.Content.ReadAsStringAsync();
                        Debug.WriteLine($"[GET] Reintento Status: {response.StatusCode}");
                    }
                }

                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException($"HTTP {response.StatusCode}: {responseContent}",
                        null, response.StatusCode);
                }

                var result = JsonSerializer.Deserialize<T>(responseContent,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR] GetAsync: {ex.Message}");
                throw;
            }
        }

        private async Task<bool> TryRefreshToken()
        {
            try
            {
                var refreshToken = TokenStorage.GetRefreshToken();
                if (string.IsNullOrEmpty(refreshToken))
                {
                    Debug.WriteLine("[REFRESH] No hay refresh token disponible");
                    return false;
                }

                Debug.WriteLine("[REFRESH] Intentando refrescar token...");
                var refreshResponse = new AuthService().RefreshToken(refreshToken);
                await refreshResponse;
                Debug.WriteLine("[REFRESH] Token refrescado exitosamente");
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR REFRESH] {ex.Message}");
                return false;
            }
        }
    }
}
