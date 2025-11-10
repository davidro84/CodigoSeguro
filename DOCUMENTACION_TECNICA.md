# 📖 Documentación Técnica - CodigoSeguro

## Tabla de Contenidos
1. [Arquitectura del Sistema](#arquitectura-del-sistema)
2. [Componentes Principales](#componentes-principales)
3. [Flujos de Proceso](#flujos-de-proceso)
4. [Configuración Detallada](#configuración-detallada)
5. [Base de Datos](#base-de-datos)
6. [Seguridad en Profundidad](#seguridad-en-profundidad)
7. [Guía de Mantenimiento](#guía-de-mantenimiento)

---

## 1. Arquitectura del Sistema

### Patrón de Arquitectura: MVC + Servicios

```
┌─────────────────────────────────────────────────────────────┐
│                        CLIENTE                               │
│  (Navegador Web - HTML/CSS/JavaScript)                       │
└───────────────────────┬─────────────────────────────────────┘
                        │ HTTP/HTTPS + JWT
                        ▼
┌─────────────────────────────────────────────────────────────┐
│                    MIDDLEWARE PIPELINE                       │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌────────────┐  │
│  │Rate      │→ │Security  │→ │JWT       │→ │Exception   │  │
│  │Limiting  │  │Headers   │  │Auth      │  │Handler     │  │
│  └──────────┘  └──────────┘  └──────────┘  └────────────┘  │
└───────────────────────┬─────────────────────────────────────┘
                        ▼
┌─────────────────────────────────────────────────────────────┐
│                      CONTROLLERS                             │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────────┐  │
│  │Auth          │  │Admin         │  │Submit            │  │
│  │Controller    │  │Controller    │  │Controller        │  │
│  └──────┬───────┘  └──────┬───────┘  └──────┬───────────┘  │
└─────────┼──────────────────┼──────────────────┼──────────────┘
          │                  │                  │
          ▼                  ▼                  ▼
┌─────────────────────────────────────────────────────────────┐
│                        SERVICES                              │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────────┐  │
│  │AuthService   │  │Input         │  │(Otros            │  │
│  │(JWT+BCrypt)  │  │Validation    │  │Servicios)        │  │
│  └──────┬───────┘  └──────────────┘  └──────────────────┘  │
└─────────┼──────────────────────────────────────────────────┘
          ▼
┌─────────────────────────────────────────────────────────────┐
│                    REPOSITORIES                              │
│  ┌──────────────┐                                            │
│  │UserRepository│                                            │
│  └──────┬───────┘                                            │
└─────────┼──────────────────────────────────────────────────┘
          ▼
┌─────────────────────────────────────────────────────────────┐
│              DATA ACCESS (Entity Framework Core)             │
│  ┌──────────────────────────────────────────────────────┐   │
│  │        ApplicationDbContext                           │   │
│  └──────────────┬───────────────────────────────────────┘   │
└─────────────────┼────────────────────────────────────────────┘
                  ▼
┌─────────────────────────────────────────────────────────────┐
│                  BASE DE DATOS (SQLite)                      │
│                     CodigoSeguro.db                          │
│  ┌────────────────────────────────────────────────────┐     │
│  │  Users Table                                        │     │
│  │  - UserID (PK, Identity)                            │     │
│  │  - Username (string, 100)                           │     │
│  │  - Email (string, 100, unique)                      │     │
│  │  - PasswordHash (string, 500, BCrypt)               │     │
│  │  - Role (string, 20, "User"/"Admin")                │     │
│  │  - CreatedAt (DateTime, UTC)                        │     │
│  └────────────────────────────────────────────────────┘     │
└─────────────────────────────────────────────────────────────┘
```

---

## 2. Componentes Principales

### 2.1 AuthService (Services/AuthService.cs)

**Responsabilidades:**
- Registro de nuevos usuarios con hashing de contraseñas
- Autenticación de usuarios (login)
- Generación de tokens JWT
- Validación de credenciales

**Métodos Principales:**

```csharp
// Registrar nuevo usuario
Task<(bool success, User? user, string? error)> RegisterAsync(
    string username, 
    string email, 
    string password, 
    string role = "User"
)
```
- Verifica email duplicado
- Valida requisitos de contraseña (mín. 8 caracteres)
- Hashea contraseña con BCrypt (WorkFactor 12)
- Persiste usuario en BD
- Retorna usuario creado o error

```csharp
// Login de usuario
Task<(bool success, User? user, string? error)> LoginAsync(
    string email, 
    string password
)
```
- Busca usuario por email
- Verifica contraseña con BCrypt.Verify()
- No revela si email existe (seguridad)
- Retorna usuario autenticado o error genérico

```csharp
// Generar token JWT
string GenerateJwtToken(User user)
```
- Lee configuración JWT de appsettings.json
- Crea claims (ID, nombre, email, rol)
- Firma token con HMAC-SHA256
- Establece expiración (60 min por defecto)
- Retorna token JWT como string

**Configuración BCrypt:**
- **Algoritmo**: BCrypt (Blowfish cipher)
- **WorkFactor**: 12 (2^12 = 4,096 iteraciones)
- **Tiempo de hash**: ~250ms en hardware moderno
- **Longitud de hash**: 60 caracteres
- **Formato**: `$2a$12$[salt][hash]`

**Ventajas de BCrypt:**
1. Salt automático (previene rainbow tables)
2. WorkFactor ajustable (escalable con hardware)
3. Resistente a timing attacks
4. Estándar de la industria

---

### 2.2 AuthController (Controllers/AuthController.cs)

**Endpoints:**

#### POST /auth/register
```json
Request:
{
  "username": "usuario",
  "email": "user@example.com",
  "password": "Password123"
}

Response (201 Created):
{
  "success": true,
  "message": "Usuario registrado exitosamente",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": {
    "userID": 1,
    "username": "usuario",
    "email": "user@example.com",
    "role": "User",
    "createdAt": "2025-01-01T00:00:00Z"
  },
  "errors": null
}

Response (400 Bad Request):
{
  "success": false,
  "message": "Error de validación",
  "token": null,
  "user": null,
  "errors": {
    "email": "El email ya está registrado"
  }
}
```

#### POST /auth/login
```json
Request:
{
  "email": "user@example.com",
  "password": "Password123"
}

Response (200 OK):
{
  "success": true,
  "message": "Login exitoso",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": { ... }
}

Response (401 Unauthorized):
{
  "success": false,
  "message": "Credenciales inválidas",
  "token": null,
  "user": null
}
```

**Características de Seguridad:**
- Rate limiting: 10 req/min por IP
- Validación de modelo con Data Annotations
- Sanitización de entrada (InputValidationService)
- Logging de intentos fallidos
- Mensajes de error genéricos (no revelan info)

---

### 2.3 AdminController (Controllers/AdminController.cs)

**Autorización Requerida:**
```csharp
[Authorize(Roles = "Admin")]
[ApiController]
[Route("[controller]")]
public class AdminController : ControllerBase
```

**Endpoints:**

#### GET /admin/users
Lista todos los usuarios del sistema.
```json
Response (200 OK):
{
  "success": true,
  "message": "Usuarios obtenidos exitosamente",
  "data": [
    {
      "userID": 1,
      "username": "admin",
      "email": "admin@example.com",
      "role": "Admin",
      "createdAt": "2025-01-01T00:00:00Z"
    }
  ]
}
```

#### DELETE /admin/users/{id}
Elimina un usuario por ID.
```json
Response (200 OK):
{
  "success": true,
  "message": "Usuario eliminado exitosamente"
}
```

#### PUT /admin/users/{id}/role
Cambia el rol de un usuario.
```json
Request:
{
  "role": "Admin"
}

Response (200 OK):
{
  "success": true,
  "message": "Rol actualizado exitosamente"
}
```

#### GET /admin/stats
Obtiene estadísticas del sistema.
```json
Response (200 OK):
{
  "success": true,
  "message": "Estadísticas obtenidas",
  "data": {
    "totalUsers": 10,
    "adminUsers": 2,
    "regularUsers": 8,
    "lastRegistration": "2025-01-01T00:00:00Z"
  }
}
```

**Seguridad:**
- Solo usuarios con rol "Admin" pueden acceder
- Validación de JWT en cada petición
- Verificación de claims (Role)
- Logging de todas las operaciones

---

## 3. Flujos de Proceso

### 3.1 Flujo de Registro

```
┌──────────┐
│ Cliente  │
│ (Browser)│
└────┬─────┘
     │ POST /auth/register
     │ { username, email, password }
     ▼
┌──────────────────┐
│ AuthController   │
│  - Validar modelo│
│  - Rate limiting │
└────┬─────────────┘
     │ RegisterAsync()
     ▼
┌──────────────────┐
│ AuthService      │
│  - Verificar     │
│    duplicados    │
│  - Validar       │
│    contraseña    │
│  - BCrypt hash   │
└────┬─────────────┘
     │ SaveChangesAsync()
     ▼
┌──────────────────┐
│ Database         │
│  INSERT User     │
└────┬─────────────┘
     │ Usuario creado
     ▼
┌──────────────────┐
│ AuthService      │
│  GenerateJWT()   │
└────┬─────────────┘
     │ Token JWT
     ▼
┌──────────────────┐
│ Cliente          │
│  - Guardar token │
│    en localStorage│
│  - Redirigir     │
└──────────────────┘
```

### 3.2 Flujo de Login

```
┌──────────┐
│ Cliente  │
└────┬─────┘
     │ POST /auth/login
     │ { email, password }
     ▼
┌──────────────────┐
│ AuthController   │
│  - Validar modelo│
│  - Rate limiting │
└────┬─────────────┘
     │ LoginAsync()
     ▼
┌──────────────────┐
│ AuthService      │
│  - Buscar usuario│
│    por email     │
└────┬─────────────┘
     │ FirstOrDefaultAsync()
     ▼
┌──────────────────┐
│ Database         │
│  SELECT User     │
└────┬─────────────┘
     │ Usuario o null
     ▼
┌──────────────────┐
│ AuthService      │
│  - BCrypt.Verify │
│    (password)    │
└────┬─────────────┘
     │ ¿Válido?
     ├─ Sí ──────────┐
     │               ▼
     │        ┌──────────────┐
     │        │ GenerateJWT()│
     │        └──────┬───────┘
     │               │ Token
     │               ▼
     │        ┌──────────────┐
     │        │ Response 200 │
     │        │ + JWT + User │
     │        └──────────────┘
     │
     └─ No ─────────┐
                    ▼
             ┌──────────────┐
             │ Response 401 │
             │ Credenciales │
             │ inválidas    │
             └──────────────┘
```

### 3.3 Flujo de Petición Protegida

```
┌──────────┐
│ Cliente  │
└────┬─────┘
     │ GET /admin/users
     │ Authorization: Bearer {jwt}
     ▼
┌──────────────────────┐
│ Rate Limit Middleware│
│  - Verificar límite  │
└────┬─────────────────┘
     │ ¿Permitido?
     ├─ Sí ──────────────┐
     │                   ▼
     │            ┌──────────────────┐
     │            │ JWT Middleware   │
     │            │  - Verificar     │
     │            │    firma         │
     │            │  - Verificar     │
     │            │    expiración    │
     │            │  - Extraer claims│
     │            └────┬─────────────┘
     │                 │ Claims válidos
     │                 ▼
     │            ┌──────────────────┐
     │            │ Authorization    │
     │            │  - Verificar rol │
     │            │    "Admin"       │
     │            └────┬─────────────┘
     │                 │ Autorizado
     │                 ▼
     │            ┌──────────────────┐
     │            │ AdminController  │
     │            │  GetUsers()      │
     │            └────┬─────────────┘
     │                 │
     │                 ▼
     │            ┌──────────────────┐
     │            │ Response 200     │
     │            │ + Lista usuarios │
     │            └──────────────────┘
     │
     └─ No (límite excedido) ──┐
                               ▼
                        ┌──────────────┐
                        │ Response 429 │
                        │ Too Many     │
                        │ Requests     │
                        └──────────────┘
```

---

## 4. Configuración Detallada

### 4.1 appsettings.json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=CodigoSeguro.db"
  },
  "JwtSettings": {
    "SecretKey": "clave-secreta-super-segura-minimo-32-caracteres-para-hmac-sha256",
    "Issuer": "CodigoSeguro",
    "Audience": "CodigoSeguroApp",
    "ExpirationMinutes": 60
  }
}
```

**Notas de Configuración:**
- **SecretKey**: Mínimo 32 caracteres para HMAC-SHA256
- **Issuer**: Identifica quién emite el token
- **Audience**: Identifica para quién es el token
- **ExpirationMinutes**: Tiempo de vida del token (recomendado: 15-60 min)

### 4.2 Program.cs - Configuración de Seguridad

```csharp
// Rate Limiting
builder.Services.AddRateLimiter(options =>
{
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(
        context => RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 100,      // 100 peticiones
                Window = TimeSpan.FromMinutes(1),  // por minuto
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0          // Sin cola
            }));
    
    options.AddFixedWindowLimiter("fixed", options =>
    {
        options.PermitLimit = 10;       // 10 peticiones
        options.Window = TimeSpan.FromMinutes(1);  // por minuto
        options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        options.QueueLimit = 0;
    });
});

// JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,           // Validar emisor
            ValidateAudience = true,         // Validar audiencia
            ValidateLifetime = true,         // Validar expiración
            ValidateIssuerSigningKey = true, // Validar firma
            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(secretKey)
            ),
            ClockSkew = TimeSpan.Zero        // Sin tolerancia
        };
    });

// Security Headers
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["X-XSS-Protection"] = "1; mode=block";
    context.Response.Headers["Referrer-Policy"] = "no-referrer";
    context.Response.Headers["Content-Security-Policy"] = 
        "default-src 'self'; script-src 'self' 'unsafe-inline' 'unsafe-hashes'; style-src 'self' 'unsafe-inline'; img-src 'self' data:;";
    
    if (context.Request.IsHttps)
    {
        context.Response.Headers["Strict-Transport-Security"] = 
            "max-age=31536000; includeSubDomains";
    }
    
    await next();
});
```

---

## 5. Base de Datos

### 5.1 Esquema de Tabla Users

```sql
CREATE TABLE Users (
    UserID INTEGER PRIMARY KEY AUTOINCREMENT,
    Username TEXT NOT NULL,
    Email TEXT NOT NULL UNIQUE,
    PasswordHash TEXT NOT NULL,
    Role TEXT NOT NULL DEFAULT 'User',
    CreatedAt TEXT NOT NULL
);

CREATE INDEX idx_users_email ON Users(Email);
CREATE INDEX idx_users_role ON Users(Role);
```

### 5.2 Ejemplo de Datos

```sql
-- Usuario regular
INSERT INTO Users (Username, Email, PasswordHash, Role, CreatedAt)
VALUES (
    'juan',
    'juan@example.com',
    '$2a$12$LQv3c1yqBWVHxkd0LHAkCOYz6TtxMQJqhN8/LewY5GyYIw8MCvvO2',
    'User',
    '2025-01-01 00:00:00'
);

-- Usuario administrador
INSERT INTO Users (Username, Email, PasswordHash, Role, CreatedAt)
VALUES (
    'admin',
    'admin@example.com',
    '$2a$12$LQv3c1yqBWVHxkd0LHAkCOYz6TtxMQJqhN8/LewY5GyYIw8MCvvO2',
    'Admin',
    '2025-01-01 00:00:00'
);
```

**Nota sobre PasswordHash:**
- El hash mostrado corresponde a la contraseña "Admin123!"
- Nunca almacenar contraseñas en texto plano
- Cada registro tiene un salt único incluido en el hash

### 5.3 Consultas Útiles

```sql
-- Ver todos los usuarios
SELECT UserID, Username, Email, Role, CreatedAt FROM Users;

-- Cambiar rol de usuario a Admin
UPDATE Users SET Role = 'Admin' WHERE Email = 'user@example.com';

-- Ver estadísticas
SELECT 
    COUNT(*) as TotalUsers,
    SUM(CASE WHEN Role = 'Admin' THEN 1 ELSE 0 END) as AdminCount,
    SUM(CASE WHEN Role = 'User' THEN 1 ELSE 0 END) as UserCount
FROM Users;

-- Eliminar usuario
DELETE FROM Users WHERE UserID = 1;

-- Usuarios creados en las últimas 24 horas
SELECT * FROM Users 
WHERE datetime(CreatedAt) > datetime('now', '-1 day');
```

---

## 6. Seguridad en Profundidad

### 6.1 Controles por Capa OWASP

| OWASP Top 10 | Control Implementado | Ubicación |
|--------------|---------------------|-----------|
| A01: Broken Access Control | Autenticación JWT + Roles | AuthService, Middleware |
| A02: Cryptographic Failures | BCrypt WorkFactor 12 | AuthService.RegisterAsync() |
| A03: Injection | Consultas parametrizadas (EF Core) | Repositories, DbContext |
| A04: Insecure Design | Principio de privilegio mínimo | AdminController, Roles |
| A05: Security Misconfiguration | Headers de seguridad | Program.cs middleware |
| A07: Auth Failures | Rate limiting + JWT | Program.cs, Controllers |
| A09: Logging Failures | ILogger en todos los servicios | AuthService, Controllers |

### 6.2 Checklist de Seguridad

#### ✅ Autenticación
- [x] Contraseñas hasheadas con BCrypt
- [x] WorkFactor 12 (4,096 iteraciones)
- [x] JWT firmado con HMAC-SHA256
- [x] Expiración de tokens (60 min)
- [x] Claims incluidos en JWT
- [x] No almacenar contraseñas en texto plano

#### ✅ Autorización
- [x] Roles definidos (User/Admin)
- [x] Atributo [Authorize] en endpoints protegidos
- [x] Validación de roles en middleware
- [x] Principio de privilegio mínimo

#### ✅ Validación de Entrada
- [x] Data Annotations en modelos
- [x] InputValidationService para sanitización
- [x] AntiXSS para prevenir XSS
- [x] Validación de formato de email
- [x] Requisitos de contraseña (min 8 chars)

#### ✅ Protección contra Ataques
- [x] Rate limiting (10-100 req/min)
- [x] Consultas parametrizadas (EF Core)
- [x] Headers de seguridad (CSP, X-Frame-Options, etc.)
- [x] HSTS para forzar HTTPS
- [x] Manejo global de excepciones

#### ✅ Logging y Monitoreo
- [x] Logging de intentos de autenticación
- [x] Logging de operaciones administrativas
- [x] Logging de errores con stack trace
- [x] ILogger en todos los servicios

---

## 7. Guía de Mantenimiento

### 7.1 Actualizar Dependencias

```bash
# Ver paquetes desactualizados
dotnet list package --outdated

# Actualizar paquete específico
dotnet add package BCrypt.Net-Next --version X.X.X

# Actualizar todos los paquetes
dotnet restore
```

### 7.2 Cambiar Configuración JWT

**Para cambiar la clave secreta:**
1. Generar nueva clave (min 32 caracteres)
2. Actualizar `appsettings.json`
3. Reiniciar aplicación
4. ⚠️ Todos los tokens anteriores quedarán inválidos

**Para cambiar expiración:**
1. Modificar `ExpirationMinutes` en `appsettings.json`
2. Reiniciar aplicación

### 7.3 Backup de Base de Datos

```bash
# Windows
copy CodigoSeguro.db CodigoSeguro_backup_$(Get-Date -Format "yyyyMMdd").db

# Linux/Mac
cp CodigoSeguro.db "CodigoSeguro_backup_$(date +%Y%m%d).db"
```

### 7.4 Auditoría de Seguridad

**Herramientas Recomendadas:**
1. **OWASP ZAP** - Scanner de vulnerabilidades
2. **Postman** - Testing de APIs
3. **SQLite Browser** - Inspección de BD
4. **dotnet-outdated** - Verificar paquetes desactualizados

**Puntos de Verificación:**
- [ ] Probar inyección SQL en todos los endpoints
- [ ] Probar XSS en campos de texto
- [ ] Verificar rate limiting
- [ ] Intentar acceso no autorizado a endpoints Admin
- [ ] Verificar expiración de tokens
- [ ] Revisar logs de seguridad

### 7.5 Troubleshooting Común

**Problema: "JWT SecretKey no configurada"**
- Verificar `appsettings.json` tiene JwtSettings.SecretKey
- Verificar longitud mínima (32 caracteres)

**Problema: "Rate limiting policy 'fixed' not found"**
- Verificar que Program.cs tiene `AddFixedWindowLimiter("fixed")`
- Reiniciar aplicación

**Problema: "Credenciales inválidas" (pero son correctas)**
- Verificar que PasswordHash en BD es BCrypt (empieza con $2a$)
- Verificar WorkFactor es 12
- Regenerar hash si es necesario

**Problema: Token expirado constantemente**
- Verificar que cliente y servidor tienen hora sincronizada
- Verificar `ClockSkew` en TokenValidationParameters

---

## 8. Referencias Técnicas

### 8.1 Documentación Oficial
- [ASP.NET Core Security](https://docs.microsoft.com/en-us/aspnet/core/security/)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [BCrypt.Net](https://github.com/BcryptNet/bcrypt.net)
- [JWT.io](https://jwt.io/)

### 8.2 Estándares de Seguridad
- [OWASP Top 10 2021](https://owasp.org/Top10/)
- [OWASP Cheat Sheet Series](https://cheatsheetseries.owasp.org/)
- [NIST Password Guidelines](https://pages.nist.gov/800-63-3/)

### 8.3 RFCs Relevantes
- [RFC 7519 - JSON Web Token (JWT)](https://tools.ietf.org/html/rfc7519)
- [RFC 2898 - PBKDF2](https://tools.ietf.org/html/rfc2898)
- [RFC 6749 - OAuth 2.0](https://tools.ietf.org/html/rfc6749)

---

**Última actualización:** Noviembre 2025  
**Versión:** 1.0.0  
**Autor:** Proyecto Educativo CodigoSeguro
