using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using CodigoSeguro.Data;
using CodigoSeguro.Models;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace CodigoSeguro.Services
{
    /// <summary>
    /// Servicio de autenticación y autorización que implementa las mejores prácticas de seguridad.
    /// 
    /// Controles de Seguridad Implementados:
    /// - OWASP A07:2021 – Identification and Authentication Failures
    ///   * Autenticación robusta con JWT
    ///   * Verificación segura de contraseñas con BCrypt
    ///   * Logging de intentos de autenticación
    ///   
    /// - OWASP A02:2021 – Cryptographic Failures
    ///   * Contraseñas hasheadas con BCrypt (WorkFactor 12)
    ///   * No almacenamiento de contraseñas en texto plano
    ///   * Tokens JWT firmados con HMAC-SHA256
    ///   
    /// - OWASP A01:2021 – Broken Access Control
    ///   * Roles de usuario (Admin/User) para control de acceso
    ///   * Claims en JWT para autorización
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthService> _logger;

        /// <summary>
        /// Constructor del servicio de autenticación.
        /// Inyecta dependencias necesarias para acceso a datos, configuración y logging.
        /// </summary>
        /// <param name="context">Contexto de base de datos para acceso a usuarios</param>
        /// <param name="configuration">Configuración de la aplicación (JWT settings)</param>
        /// <param name="logger">Logger para auditoría de eventos de seguridad</param>
        public AuthService(ApplicationDbContext context, IConfiguration configuration, ILogger<AuthService> logger)
        {
            _context = context;
            _configuration = configuration;
            _logger = logger;
        }

        /// <summary>
        /// Registra un nuevo usuario en el sistema con contraseña hasheada.
        /// 
        /// Proceso de Registro:
        /// 1. Verifica que el email no esté duplicado
        /// 2. Valida requisitos de contraseña (mínimo 8 caracteres)
        /// 3. Hashea la contraseña usando BCrypt con WorkFactor 12
        /// 4. Crea el usuario con rol por defecto "User"
        /// 5. Persiste en base de datos
        /// 6. Registra evento en logs para auditoría
        /// 
        /// Seguridad:
        /// - BCrypt WorkFactor 12: ~250ms por hash, resistente a ataques de fuerza bruta
        /// - No almacena contraseñas en texto plano
        /// - Validación de duplicados para prevenir conflictos
        /// - Logging de intentos de registro para detección de anomalías
        /// </summary>
        /// <param name="username">Nombre de usuario (3-100 caracteres, sanitizado)</param>
        /// <param name="email">Email único del usuario (validado y sanitizado)</param>
        /// <param name="password">Contraseña en texto plano (mínimo 8 caracteres)</param>
        /// <param name="role">Rol del usuario (por defecto "User", puede ser "Admin")</param>
        /// <returns>
        /// Tupla con:
        /// - success: true si el registro fue exitoso
        /// - user: objeto User creado (null si falló)
        /// - error: mensaje de error descriptivo (null si exitoso)
        /// </returns>
        public async Task<(bool success, User? user, string? error)> RegisterAsync(
            string username, 
            string email, 
            string password, 
            string role = "User")
        {
            try
            {
                // PASO 1: Verificar si el email ya existe (prevenir duplicados)
                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == email);

                if (existingUser != null)
                {
                    _logger.LogWarning("Intento de registro con email duplicado: {Email}", email);
                    return (false, null, "El email ya está registrado");
                }

                // PASO 2: Validar requisitos de contraseña
                // Nota: Validaciones adicionales (caracteres especiales, números, etc.) 
                // pueden agregarse aquí según políticas de seguridad
                if (password.Length < 8)
                {
                    return (false, null, "La contraseña debe tener al menos 8 caracteres");
                }

                // PASO 3: Hashear contraseña con BCrypt
                // WorkFactor 12 = 2^12 = 4,096 iteraciones (~250ms en hardware moderno)
                // Esto hace que cada intento de crackeo sea costoso computacionalmente
                var passwordHash = BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);

                // PASO 4: Crear objeto User
                var user = new User
                {
                    Username = username,
                    Email = email,
                    PasswordHash = passwordHash, // Solo el hash, nunca la contraseña plana
                    Role = role,                  // "User" o "Admin"
                    CreatedAt = DateTime.UtcNow  // UTC para consistencia global
                };

                // PASO 5: Persistir en base de datos
                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                // PASO 6: Logging para auditoría (OWASP A09: Security Logging)
                _logger.LogInformation("Usuario registrado exitosamente: {Username}, Role: {Role}", username, role);

                return (true, user, null);
            }
            catch (Exception ex)
            {
                // Capturar y loggear errores sin exponer detalles al cliente
                _logger.LogError(ex, "Error al registrar usuario: {Email}", email);
                return (false, null, "Error al registrar usuario");
            }
        }

        /// <summary>
        /// Verifica las credenciales del usuario durante el inicio de sesión.
        /// 
        /// Proceso de Login:
        /// 1. Busca usuario por email
        /// 2. Verifica contraseña usando BCrypt.Verify
        /// 3. No revela si el email existe o si la contraseña es incorrecta (prevención de enumeración)
        /// 4. Registra eventos para auditoría y detección de intentos maliciosos
        /// 
        /// Seguridad:
        /// - Mensajes de error genéricos ("Credenciales inválidas") para prevenir enumeración de usuarios
        /// - Verificación BCrypt resistente a timing attacks
        /// - Logging de intentos fallidos para rate limiting y detección de ataques
        /// - No expone detalles del sistema en excepciones
        /// </summary>
        /// <param name="email">Email del usuario</param>
        /// <param name="password">Contraseña en texto plano a verificar</param>
        /// <returns>
        /// Tupla con:
        /// - success: true si las credenciales son válidas
        /// - user: objeto User autenticado (null si falló)
        /// - error: mensaje de error genérico (null si exitoso)
        /// </returns>
        public async Task<(bool success, User? user, string? error)> LoginAsync(string email, string password)
        {
            try
            {
                // PASO 1: Buscar usuario por email
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == email);

                if (user == null)
                {
                    _logger.LogWarning("Intento de login con email inexistente: {Email}", email);
                    
                    // IMPORTANTE: No revelar si el email existe o no (prevención de enumeración)
                    // Siempre devolver el mismo mensaje genérico
                    return (false, null, "Credenciales inválidas");
                }

                // PASO 2: Verificar contraseña con BCrypt
                // BCrypt.Verify es resistente a timing attacks
                bool isPasswordValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);

                if (!isPasswordValid)
                {
                    _logger.LogWarning("Intento de login fallido para usuario: {Email}", email);
                    
                    // Mismo mensaje genérico para prevenir enumeración
                    return (false, null, "Credenciales inválidas");
                }

                // PASO 3: Login exitoso - registrar en logs
                _logger.LogInformation("Login exitoso para usuario: {Username}, Role: {Role}", user.Username, user.Role);

                return (true, user, null);
            }
            catch (Exception ex)
            {
                // Capturar errores sin exponer detalles
                _logger.LogError(ex, "Error al procesar login para: {Email}", email);
                return (false, null, "Error al procesar login");
            }
        }

        /// <summary>
        /// Genera un token JWT (JSON Web Token) para el usuario autenticado.
        /// 
        /// Estructura del JWT:
        /// - Header: Algoritmo (HS256) y tipo (JWT)
        /// - Payload: Claims del usuario (ID, nombre, email, rol)
        /// - Signature: HMAC-SHA256 del header+payload con clave secreta
        /// 
        /// Claims Incluidos:
        /// - NameIdentifier: ID único del usuario
        /// - Name: Nombre de usuario
        /// - Email: Email del usuario
        /// - Role: Rol para autorización (Admin/User)
        /// - Jti: ID único del token para revocación
        /// 
        /// Seguridad:
        /// - Firmado con HMAC-SHA256 (algoritmo seguro)
        /// - Expiración configurable (por defecto 60 minutos)
        /// - Clave secreta de mínimo 256 bits
        /// - Claims necesarios para autorización basada en roles
        /// </summary>
        /// <param name="user">Usuario autenticado para el cual generar el token</param>
        /// <returns>String con el token JWT firmado</returns>
        /// <exception cref="InvalidOperationException">Si la configuración JWT no está completa</exception>
        public string GenerateJwtToken(User user)
        {
            // Leer configuración JWT desde appsettings.json
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey no configurada");
            var issuer = jwtSettings["Issuer"] ?? "CodigoSeguro";
            var audience = jwtSettings["Audience"] ?? "CodigoSeguroApp";
            var expirationMinutes = int.Parse(jwtSettings["ExpirationMinutes"] ?? "60");

            // Crear credenciales de firma con HMAC-SHA256
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            // Definir claims del usuario (información incluida en el token)
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()), // ID único
                new Claim(ClaimTypes.Name, user.Username),                     // Nombre
                new Claim(ClaimTypes.Email, user.Email),                       // Email
                new Claim(ClaimTypes.Role, user.Role),                         // Rol (crítico para autorización)
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) // Token ID único
            };

            // Crear token JWT
            var token = new JwtSecurityToken(
                issuer: issuer,                                    // Quién emite el token
                audience: audience,                                // Para quién es el token
                claims: claims,                                    // Claims del usuario
                expires: DateTime.UtcNow.AddMinutes(expirationMinutes), // Expiración
                signingCredentials: credentials                    // Firma HMAC-SHA256
            );

            // Serializar token a string
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        /// <summary>
        /// Verifica si una contraseña coincide con su hash BCrypt.
        /// Útil para validaciones adicionales o cambio de contraseña.
        /// </summary>
        /// <param name="password">Contraseña en texto plano</param>
        /// <param name="passwordHash">Hash BCrypt a verificar</param>
        /// <returns>true si la contraseña coincide, false en caso contrario</returns>
        public bool VerifyPassword(string password, string passwordHash)
        {
            return BCrypt.Net.BCrypt.Verify(password, passwordHash);
        }

        /// <summary>
        /// Genera un hash BCrypt de una contraseña.
        /// Usado internamente o para operaciones de cambio de contraseña.
        /// </summary>
        /// <param name="password">Contraseña en texto plano</param>
        /// <returns>Hash BCrypt de 60 caracteres</returns>
        public string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);
        }
    }
}
