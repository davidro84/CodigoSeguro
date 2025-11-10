using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CodigoSeguro.Data;
using CodigoSeguro.Models.ViewModels;

namespace CodigoSeguro.Controllers
{
    /// <summary>
    /// Controlador administrativo protegido por autorización de roles
    /// OWASP A01:2021 – Broken Access Control
    /// Solo usuarios con rol "Admin" pueden acceder a estos endpoints
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    [Authorize(Roles = "Admin")] // Requiere rol Admin para todos los endpoints
    public class AdminController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AdminController> _logger;

        public AdminController(ApplicationDbContext context, ILogger<AdminController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Obtener todos los usuarios (solo Admin)
        /// GET /admin/users
        /// </summary>
        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var adminUsername = User.Identity?.Name ?? "Unknown";
                _logger.LogInformation("Admin {AdminUsername} solicitó lista de usuarios", adminUsername);

                var users = await _context.Users
                    .Select(u => new UserDataViewModel
                    {
                        UserID = u.UserID,
                        Username = u.Username,
                        Email = u.Email,
                        Role = u.Role,
                        CreatedAt = u.CreatedAt
                    })
                    .ToListAsync();

                return Ok(new
                {
                    Success = true,
                    Message = $"Se encontraron {users.Count} usuarios",
                    Data = users
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener lista de usuarios");
                return StatusCode(500, new { Success = false, Message = "Error interno del servidor" });
            }
        }

        /// <summary>
        /// Eliminar un usuario por ID (solo Admin)
        /// DELETE /admin/users/{id}
        /// </summary>
        [HttpDelete("users/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                var adminUsername = User.Identity?.Name ?? "Unknown";
                _logger.LogInformation("Admin {AdminUsername} intentó eliminar usuario ID: {UserId}", 
                    adminUsername, id);

                var user = await _context.Users.FindAsync(id);

                if (user == null)
                {
                    return NotFound(new { Success = false, Message = "Usuario no encontrado" });
                }

                // Prevenir que el admin se elimine a sí mismo
                var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (currentUserId == id.ToString())
                {
                    return BadRequest(new { Success = false, Message = "No puedes eliminar tu propia cuenta" });
                }

                _context.Users.Remove(user);
                await _context.SaveChangesAsync();

                _logger.LogWarning("Admin {AdminUsername} eliminó usuario: {Username} (ID: {UserId})", 
                    adminUsername, user.Username, id);

                return Ok(new { Success = true, Message = "Usuario eliminado exitosamente" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar usuario ID: {UserId}", id);
                return StatusCode(500, new { Success = false, Message = "Error interno del servidor" });
            }
        }

        /// <summary>
        /// Cambiar rol de usuario (solo Admin)
        /// PUT /admin/users/{id}/role
        /// </summary>
        [HttpPut("users/{id}/role")]
        [Consumes("application/json")]
        public async Task<IActionResult> ChangeUserRole(int id, [FromBody] ChangeRoleViewModel model)
        {
            try
            {
                var adminUsername = User.Identity?.Name ?? "Unknown";
                _logger.LogInformation("Admin {AdminUsername} intentó cambiar rol del usuario ID: {UserId} a {NewRole}", 
                    adminUsername, id, model.NewRole);

                if (model.NewRole != "User" && model.NewRole != "Admin")
                {
                    return BadRequest(new { Success = false, Message = "Rol inválido. Use 'User' o 'Admin'" });
                }

                var user = await _context.Users.FindAsync(id);

                if (user == null)
                {
                    return NotFound(new { Success = false, Message = "Usuario no encontrado" });
                }

                // Prevenir que el admin cambie su propio rol
                var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (currentUserId == id.ToString())
                {
                    return BadRequest(new { Success = false, Message = "No puedes cambiar tu propio rol" });
                }

                var oldRole = user.Role;
                user.Role = model.NewRole;
                await _context.SaveChangesAsync();

                _logger.LogWarning("Admin {AdminUsername} cambió rol de usuario {Username} de {OldRole} a {NewRole}", 
                    adminUsername, user.Username, oldRole, model.NewRole);

                return Ok(new
                {
                    Success = true,
                    Message = "Rol actualizado exitosamente",
                    Data = new UserDataViewModel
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
                _logger.LogError(ex, "Error al cambiar rol del usuario ID: {UserId}", id);
                return StatusCode(500, new { Success = false, Message = "Error interno del servidor" });
            }
        }

        /// <summary>
        /// Obtener estadísticas del sistema (solo Admin)
        /// GET /admin/stats
        /// </summary>
        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            try
            {
                var adminUsername = User.Identity?.Name ?? "Unknown";
                _logger.LogInformation("Admin {AdminUsername} solicitó estadísticas del sistema", adminUsername);

                var totalUsers = await _context.Users.CountAsync();
                var adminCount = await _context.Users.CountAsync(u => u.Role == "Admin");
                var userCount = await _context.Users.CountAsync(u => u.Role == "User");
                var recentUsers = await _context.Users
                    .Where(u => u.CreatedAt >= DateTime.UtcNow.AddDays(-7))
                    .CountAsync();

                return Ok(new
                {
                    Success = true,
                    Data = new
                    {
                        TotalUsers = totalUsers,
                        AdminUsers = adminCount,
                        RegularUsers = userCount,
                        NewUsersLast7Days = recentUsers
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener estadísticas");
                return StatusCode(500, new { Success = false, Message = "Error interno del servidor" });
            }
        }
    }

    /// <summary>
    /// ViewModel para cambiar rol de usuario
    /// </summary>
    public class ChangeRoleViewModel
    {
        public string NewRole { get; set; } = string.Empty;
    }
}
