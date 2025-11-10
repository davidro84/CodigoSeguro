using Microsoft.AspNetCore.Mvc;
using CodigoSeguro.Data;
using CodigoSeguro.Models;
using CodigoSeguro.Models.ViewModels;
using CodigoSeguro.Repositories;
using CodigoSeguro.Services;
using Microsoft.AspNetCore.RateLimiting;

namespace CodigoSeguro.Controllers
{
    /// <summary>
    /// Controller seguro siguiendo OWASP Top 10
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    [EnableRateLimiting("fixed")]
    public class SubmitController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<SubmitController> _logger;
        private const int MAX_REQUEST_SIZE = 1024 * 10; // 10KB max

        public SubmitController(ApplicationDbContext context, ILogger<SubmitController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// OWASP A03:2021 – Injection Prevention
        /// OWASP A07:2021 – Identification and Authentication Failures (Rate Limiting)
        /// Endpoint seguro para recibir datos del formulario con validación y consultas parametrizadas
        /// </summary>
        [HttpPost]
        [Consumes("application/x-www-form-urlencoded")]
        [RequestSizeLimit(MAX_REQUEST_SIZE)]
        public async Task<IActionResult> Post([FromForm] UserSubmitViewModel model)
        {
            try
            {
                // OWASP A09:2021 – Security Logging and Monitoring Failures
                _logger.LogInformation("Intento de registro de usuario desde IP: {IP}", 
                    HttpContext.Connection.RemoteIpAddress);

                // PASO 1: OWASP A03:2021 – Injection (Validación de entrada)
                var errors = new Dictionary<string, string>();

                // Validar Username
                var (isUsernameValid, sanitizedUsername, usernameError) = 
                    InputValidationService.ValidateUsername(model.Username);
                
                if (!isUsernameValid)
                {
                    errors.Add("username", usernameError ?? "Username inválido");
                    _logger.LogWarning("Username inválido recibido: {Username}", model.Username);
                }

                // Validar Email
                var (isEmailValid, sanitizedEmail, emailError) = 
                    InputValidationService.ValidateEmail(model.Email);
                
                if (!isEmailValid)
                {
                    errors.Add("email", emailError ?? "Email inválido");
                    _logger.LogWarning("Email inválido recibido: {Email}", model.Email);
                }

                // Si hay errores de validación, retornar
                if (errors.Any())
                {
                    // OWASP A09: Log de intentos fallidos
                    _logger.LogWarning("Validación fallida desde IP {IP}: {Errors}", 
                        HttpContext.Connection.RemoteIpAddress,
                        string.Join(", ", errors.Select(e => $"{e.Key}: {e.Value}")));
                    
                    return BadRequest(new UserResponseViewModel
                    {
                        Success = false,
                        Message = "Error de validación",
                        Errors = errors
                    });
                }

                // PASO 2: OWASP A03:2021 – Injection (Consultas parametrizadas)
                var repository = new UserRepository(_context);

                // Verificar si el email ya existe
                if (await repository.EmailExistsAsync(sanitizedEmail))
                {
                    _logger.LogWarning("Intento de registro con email duplicado: {Email}", sanitizedEmail);
                    
                    return Conflict(new UserResponseViewModel
                    {
                        Success = false,
                        Message = "El email ya está registrado",
                        Errors = new Dictionary<string, string> 
                        { 
                            { "email", "Este email ya está en uso" } 
                        }
                    });
                }

                // Crear usuario con consultas parametrizadas (protección contra SQL Injection)
                var user = await repository.CreateUserAsync(sanitizedUsername, sanitizedEmail);

                // OWASP A09: Log exitoso
                _logger.LogInformation("Usuario creado exitosamente: UserID={UserId}, Username={Username}", 
                    user.UserID, user.Username);

                // OWASP A04:2021 – Insecure Design
                // Retornar solo información necesaria, sin exponer detalles internos
                return Ok(new UserResponseViewModel
                {
                    Success = true,
                    Message = "Usuario registrado exitosamente",
                    Data = new UserDataViewModel
                    {
                        UserID = user.UserID,
                        Username = user.Username,
                        Email = user.Email,
                        CreatedAt = user.CreatedAt
                    }
                });
            }
            catch (Exception ex)
            {
                // OWASP A04:2021 – Insecure Design
                // OWASP A09:2021 – Security Logging
                // No exponer detalles técnicos al usuario, pero registrar todo
                _logger.LogError(ex, "Error al procesar el formulario desde IP {IP}", 
                    HttpContext.Connection.RemoteIpAddress);
                
                return StatusCode(500, new UserResponseViewModel
                {
                    Success = false,
                    Message = "Error interno del servidor",
                    Data = null,
                    Errors = null
                });
            }
        }

        /// <summary>
        /// Endpoint GET para obtener un usuario por ID (consulta parametrizada)
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                var repository = new UserRepository(_context);
                var user = await repository.GetUserByIdAsync(id);

                if (user == null)
                {
                    return NotFound(new UserResponseViewModel
                    {
                        Success = false,
                        Message = "Usuario no encontrado"
                    });
                }

                return Ok(new UserResponseViewModel
                {
                    Success = true,
                    Message = "Usuario encontrado",
                    Data = new UserDataViewModel
                    {
                        UserID = user.UserID,
                        Username = user.Username,
                        Email = user.Email,
                        CreatedAt = user.CreatedAt
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener usuario {UserId}", id);
                
                return StatusCode(500, new UserResponseViewModel
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }
    }
}
