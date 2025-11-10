using CodigoSeguro.Models;

namespace CodigoSeguro.Services
{
    /// <summary>
    /// Interfaz para servicios de autenticación y autorización
    /// OWASP A07:2021 – Identification and Authentication Failures
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Registra un nuevo usuario con contraseña hasheada
        /// </summary>
        Task<(bool success, User? user, string? error)> RegisterAsync(string username, string email, string password, string role = "User");

        /// <summary>
        /// Verifica credenciales de usuario
        /// </summary>
        Task<(bool success, User? user, string? error)> LoginAsync(string email, string password);

        /// <summary>
        /// Genera un token JWT para el usuario autenticado
        /// </summary>
        string GenerateJwtToken(User user);

        /// <summary>
        /// Verifica el hash de contraseña
        /// </summary>
        bool VerifyPassword(string password, string passwordHash);

        /// <summary>
        /// Genera hash de contraseña usando BCrypt
        /// </summary>
        string HashPassword(string password);
    }
}
