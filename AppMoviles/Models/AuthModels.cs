using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppMoviles.Models
{
    // ==================== RESPUESTAS GENÉRICAS ====================

    /// <summary>
    /// Respuesta genérica de la API
    /// </summary>
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public T? Data { get; set; }
        public string? Message { get; set; }
    }

    // ==================== SOLICITUDES ====================

    /// <summary>
    /// Solicitud para login
    /// </summary>
    public class LoginRequest
    {
        public string? Matricula { get; set; }
        public string? Contrasena { get; set; }
    }

    /// <summary>
    /// Solicitud para cambiar contraseña
    /// </summary>
    public class ChangePasswordRequest
    {
        public string? Matricula { get; set; }
        public string? Contrasena { get; set; }
    }

    /// <summary>
    /// Solicitud para refrescar token
    /// </summary>
    public class RefreshTokenRequest
    {
        public string? RefreshToken { get; set; }
    }

    /// <summary>
    /// Solicitud para recuperar contraseña
    /// </summary>
    public class ForgotPasswordRequest
    {
        public string? Matricula { get; set; }
        public string? Nombre { get; set; }
        public string? Correo { get; set; }
    }

    /// <summary>
    /// Solicitud para registrar usuario
    /// </summary>
    public class RegisterRequest
    {
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public string? Correo { get; set; }
        public string? Matricula { get; set; }
        public string? FotoUrl { get; set; }
        public string? Token { get; set; }
        public string? RefreshToken { get; set; }
    }

    // ==================== RESPUESTAS ESPECÍFICAS ====================

    /// <summary>
    /// Respuesta de login con datos del usuario
    /// </summary>
    public class LoginResponse
    {
        public bool Success { get; set; }
        public UsuarioData? Data { get; set; }
        public string? Message { get; set; }
    }

    /// <summary>
    /// Datos del usuario después del login
    /// </summary>
    public class UsuarioData
    {
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public string? Correo { get; set; }
        public string? Matricula { get; set; }
        public string? FotoUrl { get; set; }
        public string? Token { get; set; }
        public string? RefreshToken { get; set; }
    }

    /// <summary>
    /// Respuesta para recuperar contraseña
    /// </summary>
    public class OlvidarClaveResponse
    {
        public string? Correo { get; set; }
        public string? Mensaje { get; set; }
    }

    /// <summary>
    /// Respuesta para cambiar contraseña
    /// </summary>
    public class CambiarClaveResponse
    {
        public string? Mensaje { get; set; }
    }
}