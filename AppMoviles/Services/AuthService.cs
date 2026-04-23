using AppMoviles.Helpers;
using AppMoviles.Models;
using System;
using System.Diagnostics;
using System.Text.Json;
using System.Threading.Tasks;

namespace AppMoviles.Services
{
    public class AuthService : ApiService
    {
        /// <summary>
        /// Registra un usuario con su matrícula
        /// </summary>
        public async Task<ApiResponse<UsuarioData>> Register(string matricula)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(matricula))
                {
                    throw new ArgumentException("La matrícula es requerida");
                }

                Debug.WriteLine($"[REGISTRO] Matricula: {matricula}");

                var response = await PostAsync<ApiResponse<UsuarioData>>("/auth/registro", new
                {
                    matricula = matricula.Trim()
                });

                Debug.WriteLine($"[REGISTRO] Success: {response?.Success}");

                return response;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR REGISTRO] {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Activa la cuenta con el token recibido y establece la contraseña
        /// </summary>
        public async Task<ApiResponse<UsuarioData>> Activate(string token, string contrasena)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(token))
                {
                    throw new ArgumentException("El token es requerido");
                }

                if (string.IsNullOrWhiteSpace(contrasena) || contrasena.Length < 6)
                {
                    throw new ArgumentException("La contraseña debe tener mínimo 6 caracteres");
                }

                Debug.WriteLine($"[ACTIVAR] Token: {token.Substring(0, Math.Min(20, token.Length))}...");
                Debug.WriteLine($"[ACTIVAR] Contrasena length: {contrasena.Length}");

                var response = await PostAsync<ApiResponse<UsuarioData>>("/auth/activar", new
                {
                    token = token.Trim(),
                    contrasena = contrasena
                });

                if (response?.Success == true && response.Data != null)
                {
                    TokenStorage.SaveToken(response.Data.Token);
                    TokenStorage.SaveRefreshToken(response.Data.RefreshToken);
                    Debug.WriteLine($"[ACTIVAR] Token guardado exitosamente");
                }

                return response;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR ACTIVAR] {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Inicia sesión con matrícula y contraseña
        /// </summary>
        public async Task<ApiResponse<UsuarioData>> Login(string matricula, string contrasena)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(matricula) || string.IsNullOrWhiteSpace(contrasena))
                {
                    throw new ArgumentException("Matrícula y contraseña son requeridas");
                }

                Debug.WriteLine($"[LOGIN] Matricula: {matricula}");

                var response = await PostAsync<ApiResponse<UsuarioData>>("/auth/login", new
                {
                    matricula = matricula.Trim(),
                    contrasena = contrasena
                });

                if (response?.Success == true && response.Data != null)
                {
                    TokenStorage.SaveToken(response.Data.Token);
                    TokenStorage.SaveRefreshToken(response.Data.RefreshToken);
                    Debug.WriteLine($"[LOGIN] Autenticación exitosa");
                }

                return response;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR LOGIN] {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Refresca el token
        /// </summary>
        public async Task<ApiResponse<UsuarioData>> RefreshToken(string refreshToken)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(refreshToken))
                {
                    throw new ArgumentException("Refresh token es requerido");
                }

                Debug.WriteLine($"[REFRESH TOKEN] Iniciando...");

                var response = await PostAsync<ApiResponse<UsuarioData>>("/auth/refresh", new
                {
                    refreshToken = refreshToken
                });

                if (response?.Success == true && response.Data != null)
                {
                    TokenStorage.SaveToken(response.Data.Token);
                    TokenStorage.SaveRefreshToken(response.Data.RefreshToken);
                    Debug.WriteLine($"[REFRESH TOKEN] Tokens actualizados exitosamente");
                }

                return response;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR REFRESH TOKEN] {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Solicita restablecimiento de contraseña (genera clave temporal)
        /// </summary>
        public async Task<ApiResponse<OlvidarClaveResponse>> OlvidarClave(string matricula)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(matricula))
                {
                    throw new ArgumentException("La matrícula es requerida");
                }

                Debug.WriteLine($"[OLVIDAR CLAVE] Matricula: {matricula}");

                var response = await PostAsync<ApiResponse<OlvidarClaveResponse>>("/auth/olvidar", new
                {
                    matricula = matricula.Trim()
                });

                Debug.WriteLine($"[OLVIDAR CLAVE] Success: {response?.Success}");
                if (response?.Success == true)
                {
                    Debug.WriteLine($"[OLVIDAR CLAVE] Clave temporal enviada a: {response.Data?.Correo}");
                }

                return response;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR OLVIDAR CLAVE] {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Cambia la contraseña del usuario autenticado
        /// Requiere: Authorization Bearer token
        /// </summary>
        public async Task<ApiResponse<CambiarClaveResponse>> CambiarClave(string actual, string nueva)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(actual) || string.IsNullOrWhiteSpace(nueva))
                {
                    throw new ArgumentException("Contraseña actual y nueva son requeridas");
                }

                if (nueva.Length < 6)
                {
                    throw new ArgumentException("La contraseña nueva debe tener mínimo 6 caracteres");
                }

                if (actual == nueva)
                {
                    throw new ArgumentException("La contraseña nueva debe ser diferente a la actual");
                }

                Debug.WriteLine($"[CAMBIAR CLAVE] Iniciando cambio de contraseña");

                var response = await PostAsync<ApiResponse<CambiarClaveResponse>>("/auth/cambiar-clave", new
                {
                    actual = actual,
                    nueva = nueva
                }, auth: true);

                Debug.WriteLine($"[CAMBIAR CLAVE] Success: {response?.Success}");
                if (response?.Success == true)
                {
                    Debug.WriteLine($"[CAMBIAR CLAVE] Contraseña actualizada exitosamente");
                }

                return response;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR CAMBIAR CLAVE] {ex.Message}");
                throw;
            }
        }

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
    }
}
