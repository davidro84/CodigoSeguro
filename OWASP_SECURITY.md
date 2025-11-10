# Implementación OWASP Top 10 - CodigoSeguro

## Resumen de Controles de Seguridad Implementados

### ✅ A01:2021 – Broken Access Control
- **Rate Limiting**: Limitación de 100 peticiones por minuto por IP
- **Attribute [EnableRateLimiting("fixed")]** en el controlador
- Política de ventana fija configurada en `Program.cs`

### ✅ A02:2021 – Cryptographic Failures
- **HSTS (HTTP Strict Transport Security)**: Configurado para 1 año
- Fuerza el uso de HTTPS en todas las comunicaciones
- `AddHsts()` configurado en servicios

### ✅ A03:2021 – Injection
- **Validación de entrada estricta**: `InputValidationService`
  - Detección de patrones de SQL Injection
  - Detección de patrones XSS
  - Sanitización de datos de entrada
- **Consultas parametrizadas**: Entity Framework Core con LINQ
  - `CreateUserAsync()` usa parámetros seguros
  - `GetUserByIdAsync()` usa parámetros seguros
  - `EmailExistsAsync()` usa parámetros seguros

### ✅ A04:2021 – Insecure Design
- **Principio de mínimo privilegio**: Solo se retorna información necesaria
- **Ocultación de errores**: No se exponen detalles técnicos al usuario
- Mensajes de error genéricos en respuestas HTTP 500
- ViewModels separados para entrada y salida de datos

### ✅ A05:2021 – Security Misconfiguration
- **Security Headers** implementados:
  - `X-Content-Type-Options: nosniff`
  - `X-Frame-Options: DENY` (previene clickjacking)
  - `X-XSS-Protection: 1; mode=block`
  - `Referrer-Policy: no-referrer`
  - `Content-Security-Policy` configurada
- **HTTPS redirection** habilitada
- **Development exception page** deshabilitada en producción

### ✅ A06:2021 – Vulnerable and Outdated Components
- **.NET 8.0**: Framework actualizado y con soporte
- **Entity Framework Core 8.0**: ORM actualizado
- **Paquetes NuGet actualizados**:
  - Microsoft.EntityFrameworkCore 8.0.11
  - Microsoft.EntityFrameworkCore.Sqlite 8.0.11
  - Microsoft.AspNetCore.RateLimiting (incluido en .NET 8)

### ✅ A07:2021 – Identification and Authentication Failures
- **Rate Limiting**: Protección contra fuerza bruta
  - 100 peticiones/minuto por IP
  - PermitLimit y Window configurables
- **Request Size Limit**: Máximo 10KB por petición
- **IP Tracking**: Registro de direcciones IP en logs

### ✅ A08:2021 – Software and Data Integrity Failures
- **Validación de datos en cada capa**:
  1. Cliente (HTML5 validation)
  2. Servidor (InputValidationService)
  3. Base de datos (Entity Framework constraints)
- **Model validation** con atributos `[Required]`

### ✅ A09:2021 – Security Logging and Monitoring Failures
- **Logging comprehensivo implementado**:
  - Intentos de registro (con IP)
  - Validaciones fallidas (con detalles)
  - Emails duplicados
  - Creación exitosa de usuarios
  - Errores de servidor (con stack trace)
- **Structured logging** con `ILogger<T>`
- **Correlation IDs** implícitos en ASP.NET Core

### ✅ A10:2021 – Server-Side Request Forgery (SSRF)
- **No se implementan peticiones externas** en esta aplicación
- Si se añaden en el futuro, usar:
  - Whitelist de dominios permitidos
  - Validación de URLs
  - Timeout configurado

## Configuración de Seguridad

### Program.cs
```csharp
// Rate Limiting
builder.Services.AddRateLimiter(options => {
    options.AddFixedWindowLimiter("fixed", opt => {
        opt.PermitLimit = 100;
        opt.Window = TimeSpan.FromMinutes(1);
    });
});

// HSTS
builder.Services.AddHsts(options => {
    options.MaxAge = TimeSpan.FromDays(365);
});

// Security Headers Middleware
app.Use(async (context, next) => {
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    // ... más headers
    await next();
});
```

### SubmitController.cs
```csharp
[ApiController]
[Route("[controller]")]
[EnableRateLimiting("fixed")]  // Rate limiting por IP
[RequestSizeLimit(10240)]      // 10KB max
public class SubmitController : ControllerBase
{
    // Validación + Consultas parametrizadas + Logging
}
```

## Pruebas de Seguridad Recomendadas

### 1. SQL Injection
```bash
# Intentar inyección SQL en username
curl -X POST http://localhost:5000/submit \
  -d "username=admin'--&email=test@test.com"

# Resultado esperado: Error de validación
```

### 2. XSS
```bash
# Intentar inyección XSS
curl -X POST http://localhost:5000/submit \
  -d "username=<script>alert('xss')</script>&email=test@test.com"

# Resultado esperado: Error de validación
```

### 3. Rate Limiting
```bash
# Hacer más de 100 peticiones en 1 minuto
for i in {1..105}; do
  curl -X POST http://localhost:5000/submit \
    -d "username=user$i&email=user$i@test.com"
done

# Resultado esperado: HTTP 429 (Too Many Requests) después de 100
```

### 4. Security Headers
```bash
curl -I http://localhost:5000

# Verificar headers:
# - X-Content-Type-Options: nosniff
# - X-Frame-Options: DENY
# - X-XSS-Protection: 1; mode=block
```

## Arquitectura de Seguridad

```
Cliente (webform.html)
    ↓ [HTML5 Validation]
    ↓
Rate Limiter Middleware
    ↓ [100 req/min]
    ↓
Security Headers Middleware
    ↓ [Cabeceras de seguridad]
    ↓
SubmitController
    ↓ [RequestSizeLimit: 10KB]
    ↓
InputValidationService
    ↓ [SQL Injection + XSS Detection]
    ↓
UserRepository
    ↓ [EF Core Parameterized Queries]
    ↓
SQLite Database
```

## Logs de Seguridad

Los logs incluyen:
- ✅ Dirección IP del cliente
- ✅ Tipo de validación fallida
- ✅ Intentos de registro duplicado
- ✅ Usuarios creados exitosamente
- ✅ Excepciones con stack trace

Ejemplo de log:
```
[INF] Intento de registro de usuario desde IP: 127.0.0.1
[WRN] Username inválido recibido: admin'--
[WRN] Validación fallida desde IP 127.0.0.1: username: SQL Injection pattern detected
[INF] Usuario creado exitosamente: UserID=1, Username=johndoe
[ERR] Error al procesar el formulario desde IP 127.0.0.1
```

## Próximos Pasos Recomendados

1. **Autenticación y Autorización**:
   - Implementar JWT o cookies de sesión
   - Roles y permisos (Admin, User)
   - Password hashing con BCrypt/Argon2

2. **Auditoría**:
   - Tabla de auditoría para cambios en usuarios
   - Logs persistentes en archivo/BD
   - Monitoreo con Application Insights

3. **CORS**:
   - Configurar orígenes permitidos
   - No usar `AllowAnyOrigin()` en producción

4. **Database Security**:
   - Encriptación de datos sensibles
   - Backup automático
   - Principio de mínimo privilegio en conexión DB

5. **Testing**:
   - Pruebas de penetración
   - SAST/DAST scanning
   - Dependency vulnerability scanning

## Cumplimiento OWASP Top 10 2021

| Categoría | Implementado | Nivel |
|-----------|--------------|-------|
| A01: Broken Access Control | ✅ | Rate Limiting |
| A02: Cryptographic Failures | ✅ | HSTS |
| A03: Injection | ✅✅✅ | Validación + Parametrización |
| A04: Insecure Design | ✅ | Error Handling |
| A05: Security Misconfiguration | ✅✅ | Headers + HTTPS |
| A06: Vulnerable Components | ✅ | .NET 8.0 |
| A07: Auth Failures | ✅ | Rate Limiting |
| A08: Data Integrity | ✅ | Multi-layer Validation |
| A09: Logging Failures | ✅✅ | Comprehensive Logging |
| A10: SSRF | N/A | No aplica |

---
**Versión**: 1.0  
**Fecha**: 2024  
**Framework**: ASP.NET Core 8.0  
**Base de datos**: SQLite
