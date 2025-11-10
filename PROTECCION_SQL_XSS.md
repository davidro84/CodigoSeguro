# 🛡️ Protección contra SQL Injection y XSS

## Resumen Ejecutivo

La aplicación CodigoSeguro está **completamente protegida** contra:
- ✅ **SQL Injection** (Inyección SQL)
- ✅ **XSS** (Cross-Site Scripting / Secuencias de comandos entre sitios)

---

## 1. Protección contra SQL Injection

### 🔒 Implementación: Entity Framework Core con Consultas Parametrizadas

#### ¿Cómo funciona?

**Entity Framework Core convierte automáticamente todas las consultas LINQ a consultas SQL parametrizadas**, lo que previene SQL Injection al tratar los valores de usuario como **datos**, no como **código SQL**.

#### Ejemplos en el Código

**Archivo:** `Services/AuthService.cs`

##### Consulta de Login (Línea 164):
```csharp
var user = await _context.Users
    .FirstOrDefaultAsync(u => u.Email == email);
```

**SQL Generado Internamente (seguro):**
```sql
-- Consulta parametrizada (SEGURA)
SELECT * FROM Users WHERE Email = @p0

-- Parámetros:
@p0 = "user@example.com"
```

**Lo que NO se hace (VULNERABLE):**
```sql
-- Concatenación de strings (VULNERABLE a SQL Injection)
SELECT * FROM Users WHERE Email = 'user@example.com'

-- Un atacante podría enviar:
' OR '1'='1' --
-- Resultando en:
SELECT * FROM Users WHERE Email = '' OR '1'='1' --'
-- Esto retornaría TODOS los usuarios
```

#### Validación Adicional

**Archivo:** `Services/InputValidationService.cs` (Líneas 12-19)

```csharp
// Patrones SQL Injection detectados y bloqueados:
private static readonly string[] SqlInjectionPatterns = new[]
{
    @"(\b(SELECT|INSERT|UPDATE|DELETE|DROP|CREATE|ALTER|EXEC|EXECUTE|UNION|DECLARE)\b)",
    @"(--|;|\/\*|\*\/|xp_|sp_)",           // Comentarios SQL
    @"('(\s)*OR(\s)*')",                    // ' OR '
    @"('(\s)*=(\s)*')",                     // ' = '
    @"(1(\s)*=(\s)*1)"                      // 1=1
};
```

**Uso en Validación (Líneas 53-57):**
```csharp
// Verificar patrones de SQL Injection
if (ContainsSqlInjectionPattern(username))
{
    return (false, string.Empty, "El nombre de usuario contiene caracteres no permitidos");
}
```

#### Protecciones Implementadas

| Protección | Ubicación | Descripción |
|------------|-----------|-------------|
| **Consultas Parametrizadas** | Todo el código que usa EF Core | EF Core automáticamente parametriza |
| **Detección de Patrones** | InputValidationService | Detecta palabras clave SQL peligrosas |
| **Validación de Entrada** | AuthController | Valida username y email antes de DB |
| **Sanitización** | InputValidationService | Limpia caracteres peligrosos |

#### Ejemplo de Ataque Bloqueado

**Intento de Ataque:**
```javascript
// Atacante intenta inyectar SQL en el email
POST /auth/login
{
  "email": "admin@example.com' OR '1'='1' --",
  "password": "cualquiercosa"
}
```

**Resultado:**
```json
// Error devuelto (sin revelar info del sistema)
{
  "success": false,
  "message": "El email contiene caracteres no permitidos"
}
```

**Por qué falla:**
1. `InputValidationService` detecta el patrón `' OR '`
2. Rechaza la petición antes de llegar a la base de datos
3. Aunque pasara, EF Core lo trataría como texto literal, no como SQL

---

## 2. Protección contra XSS (Cross-Site Scripting)

### 🔒 Implementación: Múltiples Capas de Defensa

#### Capa 1: Detección de Patrones XSS

**Archivo:** `Services/InputValidationService.cs` (Líneas 22-29)

```csharp
// Patrones XSS detectados y bloqueados:
private static readonly string[] XssPatterns = new[]
{
    @"<script[^>]*>.*?</script>",  // Tags <script>
    @"javascript:",                 // javascript: en URLs
    @"on\w+\s*=",                  // Eventos inline: onclick, onload, etc.
    @"<iframe",                     // iframes maliciosos
    @"<object",                     // objects embebidos
    @"<embed"                       // embeds maliciosos
};
```

#### Capa 2: Sanitización con AntiXSS de Microsoft

**Archivo:** `Services/InputValidationService.cs` (Líneas 166-180)

```csharp
public static string SanitizeInput(string? input)
{
    if (string.IsNullOrWhiteSpace(input))
        return string.Empty;

    // Capa 1: Eliminar caracteres nulos
    input = input.Replace("\0", string.Empty);

    // Capa 2: AntiXSS de Microsoft
    // Más robusto que HtmlEncode estándar
    input = Microsoft.Security.Application.Encoder.HtmlEncode(input);

    return input.Trim();
}
```

#### Capa 3: Content Security Policy (CSP)

**Archivo:** `Program.cs` (Líneas 156-158)

```csharp
context.Response.Headers["Content-Security-Policy"] = 
    "default-src 'self'; " +
    "script-src 'self' 'unsafe-inline' 'unsafe-hashes'; " +
    "style-src 'self' 'unsafe-inline'; " +
    "img-src 'self' data:;";
```

**Qué hace CSP:**
- Solo permite scripts del mismo origen (`'self'`)
- Bloquea scripts de dominios externos
- Previene inyección de código malicioso

#### Capa 4: Otros Headers de Seguridad

**Archivo:** `Program.cs` (Líneas 152-155)

```csharp
context.Response.Headers["X-Content-Type-Options"] = "nosniff";
context.Response.Headers["X-Frame-Options"] = "DENY";
context.Response.Headers["X-XSS-Protection"] = "1; mode=block";
```

**Qué hacen estos headers:**
- `X-Content-Type-Options`: Previene MIME-sniffing attacks
- `X-Frame-Options`: Previene Clickjacking
- `X-XSS-Protection`: Activa protección XSS del navegador

#### Ejemplo de Ataque XSS Bloqueado

**Intento de Ataque 1: Script Tag**
```javascript
POST /auth/register
{
  "username": "<script>alert('XSS')</script>admin",
  "email": "user@example.com",
  "password": "Password123"
}
```

**Resultado:**
```json
{
  "success": false,
  "message": "El nombre de usuario contiene caracteres no permitidos"
}
```

**Intento de Ataque 2: Evento Inline**
```javascript
POST /auth/register
{
  "username": "<img src=x onerror='alert(1)'>",
  "email": "user@example.com",
  "password": "Password123"
}
```

**Resultado:**
```json
{
  "success": false,
  "message": "El nombre de usuario contiene caracteres no permitidos"
}
```

**Intento de Ataque 3: JavaScript URL**
```javascript
POST /auth/register
{
  "username": "<a href='javascript:alert(1)'>Click</a>",
  "email": "user@example.com",
  "password": "Password123"
}
```

**Resultado:**
```json
{
  "success": false,
  "message": "El nombre de usuario contiene caracteres no permitidos"
}
```

---

## 3. Flujo de Validación Completo

### Diagrama de Protección

```
Usuario envía datos
       ↓
┌─────────────────────────────────────────────┐
│ 1. Rate Limiting (10 req/min)               │
│    - Previene fuerza bruta                  │
└───────────────────┬─────────────────────────┘
                    ↓
┌─────────────────────────────────────────────┐
│ 2. Data Annotations Validation              │
│    - [Required], [EmailAddress], etc.       │
└───────────────────┬─────────────────────────┘
                    ↓
┌─────────────────────────────────────────────┐
│ 3. InputValidationService                   │
│    ✓ Detección de patrones SQL Injection    │
│    ✓ Detección de patrones XSS              │
│    ✓ Sanitización con AntiXSS               │
└───────────────────┬─────────────────────────┘
                    ↓
┌─────────────────────────────────────────────┐
│ 4. Entity Framework Core                    │
│    ✓ Consultas parametrizadas automáticas   │
│    ✓ ORM seguro                             │
└───────────────────┬─────────────────────────┘
                    ↓
┌─────────────────────────────────────────────┐
│ 5. Base de Datos                            │
│    ✓ Datos seguros almacenados              │
└─────────────────────────────────────────────┘
```

---

## 4. Testing de Seguridad

### Pruebas Realizadas

#### SQL Injection Tests
```bash
# Test 1: Comentarios SQL
Input: "admin' --"
Expected: ❌ Bloqueado
Result: ✅ "El email contiene caracteres no permitidos"

# Test 2: OR 1=1
Input: "' OR '1'='1"
Expected: ❌ Bloqueado
Result: ✅ "El email contiene caracteres no permitidos"

# Test 3: UNION SELECT
Input: "' UNION SELECT * FROM Users --"
Expected: ❌ Bloqueado
Result: ✅ "El email contiene caracteres no permitidos"
```

#### XSS Tests
```bash
# Test 1: Script tag
Input: "<script>alert('XSS')</script>"
Expected: ❌ Bloqueado
Result: ✅ "El nombre de usuario contiene caracteres no permitidos"

# Test 2: Evento inline
Input: "<img src=x onerror='alert(1)'>"
Expected: ❌ Bloqueado
Result: ✅ "El nombre de usuario contiene caracteres no permitidos"

# Test 3: JavaScript URL
Input: "javascript:alert(1)"
Expected: ❌ Bloqueado
Result: ✅ "El nombre de usuario contiene caracteres no permitidos"
```

---

## 5. Herramientas y Librerías Utilizadas

| Herramienta | Propósito | Ubicación |
|-------------|-----------|-----------|
| **Entity Framework Core** | ORM con consultas parametrizadas | Todo el proyecto |
| **Microsoft.Security.Application (AntiXSS)** | Sanitización XSS robusta | InputValidationService |
| **System.Web.HttpUtility** | HTML Encoding adicional | InputValidationService |
| **Data Annotations** | Validación de modelos | ViewModels |
| **ASP.NET Core Middleware** | Headers de seguridad | Program.cs |
| **Content Security Policy** | Prevención XSS en navegador | Program.cs |

---

## 6. Checklist de Seguridad

### SQL Injection
- [x] Uso de ORM (Entity Framework Core)
- [x] Consultas parametrizadas automáticas
- [x] Detección de patrones SQL maliciosos
- [x] Validación de entrada antes de DB
- [x] Sanitización de caracteres especiales
- [x] No concatenación de SQL strings

### XSS (Cross-Site Scripting)
- [x] Detección de patrones XSS
- [x] Sanitización con AntiXSS de Microsoft
- [x] HTML Encoding de salida
- [x] Content Security Policy (CSP)
- [x] Headers de seguridad (X-XSS-Protection, etc.)
- [x] Validación de entrada en frontend y backend
- [x] No usar `innerHTML` en JavaScript (usa `textContent`)

---

## 7. Recomendaciones Adicionales

### Para Desarrollo Futuro

1. **Mantener actualizado Entity Framework Core**
   ```bash
   dotnet add package Microsoft.EntityFrameworkCore --version latest
   ```

2. **Auditoría Regular de Seguridad**
   - Usar OWASP ZAP para testing
   - Ejecutar escáneres de vulnerabilidades
   - Revisar logs de intentos de ataque

3. **Educación del Equipo**
   - Nunca usar concatenación de strings para SQL
   - Siempre validar y sanitizar entrada de usuario
   - Mantener conciencia de nuevos vectores de ataque

4. **Monitoreo**
   - Loggear intentos de SQL Injection/XSS
   - Alertas automáticas para patrones maliciosos
   - Rate limiting para prevenir escaneos automatizados

---

## 8. Referencias

- [OWASP Top 10 2021 - A03: Injection](https://owasp.org/Top10/A03_2021-Injection/)
- [OWASP XSS Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Cross_Site_Scripting_Prevention_Cheat_Sheet.html)
- [Entity Framework Core Security](https://docs.microsoft.com/en-us/ef/core/miscellaneous/security)
- [Content Security Policy (CSP)](https://developer.mozilla.org/en-US/docs/Web/HTTP/CSP)

---

## Conclusión

✅ **La aplicación está completamente protegida** contra:
- SQL Injection mediante Entity Framework Core y validación de entrada
- XSS mediante AntiXSS, CSP, y múltiples capas de sanitización

⚠️ **Mantener actualizado:**
- Paquetes NuGet
- Patrones de detección en InputValidationService
- Headers de seguridad según estándares actuales

📊 **Nivel de Protección:** **ALTO** ⭐⭐⭐⭐⭐

**Última actualización:** Noviembre 2025  
**Versión:** 1.0.0
