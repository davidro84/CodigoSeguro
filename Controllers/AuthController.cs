using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using CodigoSeguro.Models.ViewModels;
using CodigoSeguro.Services;

namespace CodigoSeguro.Controllers
{
    /// <summary>
    /// Controlador de autenticación
    /// OWASP A07:2021 – Identification and Authentication Failures
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    [EnableRateLimiting("fixed")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        /// <summary>
        /// Registrar nuevo usuario
        /// POST /auth/register
        /// </summary>
        [HttpPost("register")]
        [Consumes("application/json")]
        [RequestSizeLimit(1024 * 10)] // 10KB max
        public async Task<IActionResult> Register([FromBody] RegisterViewModel model)
        {
            try
            {
                _logger.LogInformation("Intento de registro desde IP: {IP}", 
                    HttpContext.Connection.RemoteIpAddress);

                // Validar modelo
                if (!ModelState.IsValid)
                {
                    var errors = ModelState
                        .Where(x => x.Value?.Errors.Count > 0)
                        .ToDictionary(
                            kvp => kvp.Key.ToLower(),
                            kvp => kvp.Value?.Errors.First().ErrorMessage ?? "Error de validación"
                        );

                    return BadRequest(new AuthResponseViewModel
                    {
                        Success = false,
                        Message = "Error de validación",
                        Errors = errors
                    });
                }

                // Validación adicional con InputValidationService
                var (isUsernameValid, sanitizedUsername, usernameError) = 
                    InputValidationService.ValidateUsername(model.Username);
                
                if (!isUsernameValid)
                {
                    _logger.LogWarning("Username inválido en registro: {Username}", model.Username);
                    return BadRequest(new AuthResponseViewModel
                    {
                        Success = false,
                        Message = "Error de validación",
                        Errors = new Dictionary<string, string> 
                        { 
                            { "username", usernameError ?? "Username inválido" } 
                        }
                    });
                }

                var (isEmailValid, sanitizedEmail, emailError) = 
                    InputValidationService.ValidateEmail(model.Email);
                
                if (!isEmailValid)
                {
                    _logger.LogWarning("Email inválido en registro: {Email}", model.Email);
                    return BadRequest(new AuthResponseViewModel
                    {
                        Success = false,
                        Message = "Error de validación",
                        Errors = new Dictionary<string, string> 
                        { 
                            { "email", emailError ?? "Email inválido" } 
                        }
                    });
                }

                // Registrar usuario
                var (success, user, error) = await _authService.RegisterAsync(
                    sanitizedUsername, 
                    sanitizedEmail, 
                    model.Password
                );

                if (!success || user == null)
                {
                    return BadRequest(new AuthResponseViewModel
                    {
                        Success = false,
                        Message = error ?? "Error al registrar usuario"
                    });
                }

                // Generar token JWT
                var token = _authService.GenerateJwtToken(user);

                _logger.LogInformation("Usuario registrado y autenticado: {Username}", user.Username);

                return Ok(new AuthResponseViewModel
                {
                    Success = true,
                    Message = "Usuario registrado exitosamente",
                    Token = token,
                    User = new UserDataViewModel
                    {
                        UserID = user.UserID,
                        Username = user.Username,
                        Email = user.Email,
                        Role = user.Role,
                        CreatedAt = user.CreatedAt
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al procesar registro desde IP {IP}", 
                    HttpContext.Connection.RemoteIpAddress);
                
                return StatusCode(500, new AuthResponseViewModel
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Iniciar sesión
        /// POST /auth/login
        /// </summary>
        [HttpPost("login")]
        [Consumes("application/json")]
        [RequestSizeLimit(1024 * 10)] // 10KB max
        public async Task<IActionResult> Login([FromBody] LoginViewModel model)
        {
            try
            {
                _logger.LogInformation("Intento de login desde IP: {IP}", 
                    HttpContext.Connection.RemoteIpAddress);

                // Validar modelo
                if (!ModelState.IsValid)
                {
                    var errors = ModelState
                        .Where(x => x.Value?.Errors.Count > 0)
                        .ToDictionary(
                            kvp => kvp.Key.ToLower(),
                            kvp => kvp.Value?.Errors.First().ErrorMessage ?? "Error de validación"
                        );

                    return BadRequest(new AuthResponseViewModel
                    {
                        Success = false,
                        Message = "Error de validación",
                        Errors = errors
                    });
                }

                // Verificar credenciales
                var (success, user, error) = await _authService.LoginAsync(model.Email, model.Password);

                if (!success || user == null)
                {
                    // No revelar si el usuario existe o no (seguridad)
                    _logger.LogWarning("Login fallido desde IP {IP} para email: {Email}", 
                        HttpContext.Connection.RemoteIpAddress, model.Email);
                    
                    return Unauthorized(new AuthResponseViewModel
                    {
                        Success = false,
                        Message = "Credenciales inválidas"
                    });
                }

                // Generar token JWT
                var token = _authService.GenerateJwtToken(user);

                _logger.LogInformation("Login exitoso para usuario: {Username}, Role: {Role}", 
                    user.Username, user.Role);

                return Ok(new AuthResponseViewModel
                {
                    Success = true,
                    Message = "Login exitoso",
                    Token = token,
                    User = new UserDataViewModel
                    {
                        UserID = user.UserID,
                        Username = user.Username,
                        Email = user.Email,
                        Role = user.Role,
                        CreatedAt = user.CreatedAt
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al procesar login desde IP {IP}", 
                    HttpContext.Connection.RemoteIpAddress);
                
                return StatusCode(500, new AuthResponseViewModel
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }
    }
}
