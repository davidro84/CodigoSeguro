using System.ComponentModel.DataAnnotations;

namespace CodigoSeguro.Models.ViewModels
{
    /// <summary>
    /// ViewModel para registro de nuevos usuarios
    /// </summary>
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "El username es requerido")]
        [MaxLength(100)]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "El email es requerido")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es requerida")]
        [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres")]
        [MaxLength(100)]
        public string Password { get; set; } = string.Empty;
    }

    /// <summary>
    /// ViewModel para inicio de sesión
    /// </summary>
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El email es requerido")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es requerida")]
        public string Password { get; set; } = string.Empty;
    }

    /// <summary>
    /// ViewModel para respuesta de autenticación exitosa
    /// </summary>
    public class AuthResponseViewModel
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Token { get; set; }
        public UserDataViewModel? User { get; set; }
        public Dictionary<string, string>? Errors { get; set; }
    }
}
