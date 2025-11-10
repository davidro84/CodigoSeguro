using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CodigoSeguro.Models
{
    /// <summary>
    /// Modelo de entidad User que representa un usuario del sistema.
    /// 
    /// Seguridad:
    /// - OWASP A02: PasswordHash almacena contraseñas hasheadas con BCrypt, nunca en texto plano
    /// - OWASP A01: Role permite control de acceso basado en roles (RBAC)
    /// - OWASP A03: Validaciones de datos con Data Annotations para prevenir inyección
    /// 
    /// Roles disponibles:
    /// - "User": Usuario estándar con permisos básicos
    /// - "Admin": Administrador con acceso completo al sistema
    /// </summary>
    [Table("Users")]
    public class User
    {
        /// <summary>
        /// Identificador único del usuario (clave primaria).
        /// Generado automáticamente por la base de datos.
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserID { get; set; }

        /// <summary>
        /// Nombre de usuario para display.
        /// Requisitos: 3-100 caracteres, sanitizado por InputValidationService.
        /// </summary>
        [Required(ErrorMessage = "El nombre de usuario es requerido")]
        [MaxLength(100, ErrorMessage = "El nombre de usuario no puede exceder 100 caracteres")]
        public string Username { get; set; } = string.Empty;

        /// <summary>
        /// Email único del usuario, usado para autenticación.
        /// Requisitos: Formato email válido, único en la base de datos.
        /// </summary>
        [Required(ErrorMessage = "El email es requerido")]
        [MaxLength(100, ErrorMessage = "El email no puede exceder 100 caracteres")]
        [EmailAddress(ErrorMessage = "El formato del email no es válido")]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Hash BCrypt de la contraseña del usuario.
        /// 
        /// IMPORTANTE: Nunca almacenar contraseñas en texto plano.
        /// - BCrypt genera hashes de 60 caracteres
        /// - WorkFactor 12 = ~250ms por hash (resistente a fuerza bruta)
        /// - Incluye salt automático (previene rainbow tables)
        /// 
        /// Ejemplo de hash BCrypt:
        /// $2a$12$LQv3c1yqBWVHxkd0LHAkCOYz6TtxMQJqhN8/LewY5GyYIw8MCvvO2
        /// 
        /// Formato: $2a$ = algoritmo, 12 = work factor, resto = salt + hash
        /// </summary>
        [Required(ErrorMessage = "El hash de contraseña es requerido")]
        [MaxLength(500, ErrorMessage = "El hash de contraseña no puede exceder 500 caracteres")]
        public string PasswordHash { get; set; } = string.Empty;

        /// <summary>
        /// Rol del usuario para control de acceso basado en roles (RBAC).
        /// 
        /// Valores permitidos:
        /// - "User": Rol por defecto, acceso básico al sistema
        /// - "Admin": Rol administrativo, acceso completo a todas las funciones
        /// 
        /// Usado en:
        /// - JWT Claims (ClaimTypes.Role)
        /// - Atributo [Authorize(Roles = "Admin")]
        /// - Políticas de autorización
        /// </summary>
        [Required(ErrorMessage = "El rol es requerido")]
        [MaxLength(20, ErrorMessage = "El rol no puede exceder 20 caracteres")]
        public string Role { get; set; } = "User";

        /// <summary>
        /// Fecha y hora de creación del usuario en UTC.
        /// Usado para auditoría y reportes.
        /// 
        /// Nota: Siempre usar UTC para evitar problemas de zona horaria.
        /// </summary>
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
