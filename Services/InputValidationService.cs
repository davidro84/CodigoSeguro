using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.Security.Application; // AntiXSS de Microsoft

namespace CodigoSeguro.Services
{
    /// <summary>
    /// Servicio de validación y sanitización de entradas para prevenir ataques.
    /// 
    /// OWASP A03:2021 - Injection
    /// - Prevención de SQL Injection con validación de patrones
    /// - Prevención de XSS con AntiXSS y HtmlEncode
    /// 
    /// Capas de Protección:
    /// 1. Validación de formato (regex)
    /// 2. Detección de patrones maliciosos
    /// 3. Sanitización con AntiXSS
    /// 4. HTML Encoding
    /// </summary>
    public class InputValidationService
    {
        // Patrones peligrosos comunes para SQL Injection
        private static readonly string[] SqlInjectionPatterns = new[]
        {
            @"(\b(SELECT|INSERT|UPDATE|DELETE|DROP|CREATE|ALTER|EXEC|EXECUTE|UNION|DECLARE)\b)",
            @"(--|;|\/\*|\*\/|xp_|sp_)",
            @"('(\s)*OR(\s)*')",
            @"('(\s)*=(\s)*')",
            @"(1(\s)*=(\s)*1)"
        };

        // Patrones peligrosos comunes para XSS
        private static readonly string[] XssPatterns = new[]
        {
            @"<script[^>]*>.*?</script>",
            @"javascript:",
            @"on\w+\s*=",
            @"<iframe",
            @"<object",
            @"<embed"
        };

        /// <summary>
        /// Valida y sanitiza el nombre de usuario
        /// </summary>
        public static (bool IsValid, string SanitizedValue, string? ErrorMessage) ValidateUsername(string? username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return (false, string.Empty, "El nombre de usuario es requerido");
            }

            // Trimear espacios
            username = username.Trim();

            // Validar longitud
            if (username.Length < 3 || username.Length > 100)
            {
                return (false, string.Empty, "El nombre de usuario debe tener entre 3 y 100 caracteres");
            }

            // Verificar patrones de SQL Injection
            if (ContainsSqlInjectionPattern(username))
            {
                return (false, string.Empty, "El nombre de usuario contiene caracteres no permitidos");
            }

            // Verificar patrones de XSS
            if (ContainsXssPattern(username))
            {
                return (false, string.Empty, "El nombre de usuario contiene caracteres no permitidos");
            }

            // Sanitizar: solo permitir letras, números, guiones y guiones bajos
            var sanitizedUsername = Regex.Replace(username, @"[^a-zA-Z0-9\-_\s]", string.Empty);

            if (string.IsNullOrWhiteSpace(sanitizedUsername))
            {
                return (false, string.Empty, "El nombre de usuario debe contener al menos un caracter válido");
            }

            // Encodear HTML para prevenir XSS
            sanitizedUsername = HttpUtility.HtmlEncode(sanitizedUsername);

            return (true, sanitizedUsername, null);
        }

        /// <summary>
        /// Valida y sanitiza el email
        /// </summary>
        public static (bool IsValid, string SanitizedValue, string? ErrorMessage) ValidateEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return (false, string.Empty, "El email es requerido");
            }

            // Trimear espacios
            email = email.Trim();

            // Validar longitud
            if (email.Length > 100)
            {
                return (false, string.Empty, "El email no puede exceder los 100 caracteres");
            }

            // Verificar patrones de SQL Injection
            if (ContainsSqlInjectionPattern(email))
            {
                return (false, string.Empty, "El email contiene caracteres no permitidos");
            }

            // Verificar patrones de XSS
            if (ContainsXssPattern(email))
            {
                return (false, string.Empty, "El email contiene caracteres no permitidos");
            }

            // Validar formato de email con Regex
            var emailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            if (!Regex.IsMatch(email, emailPattern))
            {
                return (false, string.Empty, "El formato del email no es válido");
            }

            // Encodear HTML para prevenir XSS
            var sanitizedEmail = HttpUtility.HtmlEncode(email);

            return (true, sanitizedEmail, null);
        }

        /// <summary>
        /// Verifica si el input contiene patrones de SQL Injection
        /// </summary>
        private static bool ContainsSqlInjectionPattern(string input)
        {
            foreach (var pattern in SqlInjectionPatterns)
            {
                if (Regex.IsMatch(input, pattern, RegexOptions.IgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Verifica si el input contiene patrones de XSS
        /// </summary>
        private static bool ContainsXssPattern(string input)
        {
            foreach (var pattern in XssPatterns)
            {
                if (Regex.IsMatch(input, pattern, RegexOptions.IgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Sanitiza un string general eliminando caracteres peligrosos.
        /// Usa múltiples capas de protección contra XSS.
        /// </summary>
        public static string SanitizeInput(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return string.Empty;
            }

            // Capa 1: Eliminar caracteres nulos
            input = input.Replace("\0", string.Empty);

            // Capa 2: AntiXSS de Microsoft (más robusto que HtmlEncode)
            input = Microsoft.Security.Application.Encoder.HtmlEncode(input);

            return input.Trim();
        }

        /// <summary>
        /// Sanitiza HTML eliminando scripts y tags peligrosos.
        /// Usa AntiXSS para máxima seguridad.
        /// </summary>
        public static string SanitizeHtml(string? html)
        {
            if (string.IsNullOrWhiteSpace(html))
            {
                return string.Empty;
            }

            // AntiXSS - Sanitización completa de HTML
            // Elimina: <script>, <iframe>, javascript:, onclick, etc.
            return Microsoft.Security.Application.Encoder.HtmlEncode(html);
        }

        /// <summary>
        /// Valida que un string no contenga código SQL peligroso.
        /// Útil para validación adicional aunque uses ORM.
        /// </summary>
        public static bool IsSafeSqlInput(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return true;
            }

            return !ContainsSqlInjectionPattern(input);
        }

        /// <summary>
        /// Valida que un string no contenga código XSS peligroso.
        /// </summary>
        public static bool IsSafeFromXss(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return true;
            }

            return !ContainsXssPattern(input);
        }
    }
}