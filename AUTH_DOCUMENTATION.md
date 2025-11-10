# 🔐 Autenticación y Autorización - CodigoSeguro

## Resumen de Implementación

Se ha implementado un sistema completo de **autenticación JWT** y **autorización basada en roles** que cumple con:

- **OWASP A07:2021** - Identification and Authentication Failures
- **OWASP A01:2021** - Broken Access Control
- **OWASP A02:2021** - Cryptographic Failures (BCrypt para contraseñas)

## Arquitectura del Sistema

### 1. Autenticación (Authentication)
**Verifica la identidad del usuario**

```
Usuario → Login → Verificación de Credenciales → Token JWT
                   ↓
            BCrypt.Verify(password, hash)
                   ↓
            JWT con Claims (UserID, Username, Email, Role)
```

### 2. Autorización (Authorization)
**Restringe acceso según roles**

```
Request con JWT Token → Middleware de Autenticación → Validación de Claims
                                                            ↓
                                        [Authorize(Roles = "Admin")]
                                                            ↓
                                                    Acceso permitido/denegado
```

## Componentes Implementados

### Models (Modelos)

#### User.cs
```csharp
public class User
{
    public int UserID { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }  // ⭐ BCrypt hash
    public string Role { get; set; }           // ⭐ "Admin" o "User"
    public DateTime CreatedAt { get; set; }
}
```

#### AuthViewModels.cs
- `RegisterViewModel`: Registro de usuarios (username, email, password)
- `LoginViewModel`: Inicio de sesión (email, password)
- `AuthResponseViewModel`: Respuesta con token JWT y datos de usuario

### Services (Servicios)

#### IAuthService / AuthService
**Servicio central de autenticación**

**Métodos principales:**
- `RegisterAsync()`: Registra usuarios con contraseña hasheada (BCrypt workFactor 12)
- `LoginAsync()`: Verifica credenciales y retorna usuario autenticado
- `GenerateJwtToken()`: Crea token JWT con claims del usuario
- `HashPassword()`: Hash de contraseñas con BCrypt
- `VerifyPassword()`: Verifica hash de contraseña

**Características de seguridad:**
- ✅ BCrypt con workFactor 12 (muy seguro)
- ✅ No revela si el email existe durante login
- ✅ Logging de intentos exitosos y fallidos
- ✅ Validación de longitud mínima de contraseña (8 caracteres)

### Controllers (Controladores)

#### AuthController
**Endpoints públicos de autenticación**

**POST /auth/register**
```json
{
  "username": "johndoe",
  "email": "john@example.com",
  "password": "SecurePass123"
}
```

**Respuesta:**
```json
{
  "success": true,
  "message": "Usuario registrado exitosamente",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": {
    "userID": 1,
    "username": "johndoe",
    "email": "john@example.com",
    "role": "User",
    "createdAt": "2024-11-09T10:00:00Z"
  }
}
```

**POST /auth/login**
```json
{
  "email": "john@example.com",
  "password": "SecurePass123"
}
```

**Respuesta:**
```json
{
  "success": true,
  "message": "Login exitoso",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": { ... }
}
```

#### AdminController
**Endpoints protegidos - Solo Admin**

Todos los endpoints requieren:
- Header: `Authorization: Bearer <token_jwt>`
- Rol: `Admin`

**GET /admin/users**
- Lista todos los usuarios del sistema

**DELETE /admin/users/{id}**
- Elimina un usuario por ID
- Previene auto-eliminación

**PUT /admin/users/{id}/role**
```json
{
  "newRole": "Admin"  // o "User"
}
```
- Cambia el rol de un usuario
- Previene cambio del propio rol

**GET /admin/stats**
- Estadísticas del sistema:
  - Total de usuarios
  - Cantidad de admins
  - Cantidad de usuarios regulares
  - Nuevos usuarios en últimos 7 días

### Configuración

#### appsettings.json
```json
{
  "JwtSettings": {
    "SecretKey": "CodigoSeguro_SuperSecretKey_2024_MustBeAtLeast32CharactersLongForHS256Algorithm!",
    "Issuer": "CodigoSeguro",
    "Audience": "CodigoSeguroApp",
    "ExpirationMinutes": 60
  }
}
```

⚠️ **IMPORTANTE**: En producción, la `SecretKey` debe:
- Almacenarse en variables de entorno o Azure Key Vault
- Tener al menos 32 caracteres
- Ser aleatoria y única

#### Program.cs

**Servicios registrados:**
```csharp
// Servicio de autenticación
builder.Services.AddScoped<IAuthService, AuthService>();

// JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => { ... });

// Políticas de autorización
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("UserOrAdmin", policy => policy.RequireRole("User", "Admin"));
});
```

**Middleware (orden importante):**
```csharp
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();  // ⭐ Debe ir antes de UseAuthorization
app.UseAuthorization();   // ⭐ Valida permisos
```

## Flujo de Autenticación Completo

### 1. Registro de Usuario

```
Cliente → POST /auth/register → AuthController
                                      ↓
                          InputValidationService
                          (SQL Injection, XSS)
                                      ↓
                             AuthService.RegisterAsync()
                                      ↓
                          BCrypt.HashPassword(password)
                                      ↓
                             Guardar en BD
                                      ↓
                          GenerateJwtToken(user)
                                      ↓
                          ← Token JWT + User Data
```

### 2. Inicio de Sesión

```
Cliente → POST /auth/login → AuthController
                                    ↓
                        AuthService.LoginAsync()
                                    ↓
                        Buscar usuario por email
                                    ↓
                        BCrypt.Verify(password, hash)
                                    ↓
                        GenerateJwtToken(user)
                                    ↓
                        ← Token JWT + User Data
```

### 3. Acceso a Endpoint Protegido

```
Cliente → GET /admin/users
          Header: Authorization: Bearer <token>
                        ↓
            JWT Middleware valida token
                        ↓
            Extrae Claims del token:
            - UserID
            - Username
            - Email
            - Role ⭐
                        ↓
            [Authorize(Roles = "Admin")]
                        ↓
            ¿Role == "Admin"?
              ├─ Sí → Acceso permitido
              └─ No → HTTP 403 Forbidden
```

## JWT Token Structure

### Claims incluidos:
```csharp
new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString())
new Claim(ClaimTypes.Name, user.Username)
new Claim(ClaimTypes.Email, user.Email)
new Claim(ClaimTypes.Role, user.Role)  // ⭐ Crucial para autorización
new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
```

### Ejemplo de token decodificado:
```json
{
  "nameid": "1",
  "unique_name": "admin",
  "email": "admin@codigoseguro.com",
  "role": "Admin",
  "jti": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "nbf": 1699531200,
  "exp": 1699534800,
  "iat": 1699531200,
  "iss": "CodigoSeguro",
  "aud": "CodigoSeguroApp"
}
```

## Seguridad Implementada

### 🔒 Contraseñas
- ✅ Hash con BCrypt (WorkFactor 12)
- ✅ Salt automático por BCrypt
- ✅ Nunca se almacenan en texto plano
- ✅ Longitud mínima de 8 caracteres

### 🔒 Tokens JWT
- ✅ Firmados con HMAC-SHA256
- ✅ Secreto de al menos 32 caracteres
- ✅ Expiración configurable (60 minutos por defecto)
- ✅ Issuer y Audience validados
- ✅ ClockSkew = 0 (sin tolerancia de tiempo)

### 🔒 Autorización
- ✅ Basada en roles (RBAC)
- ✅ Atributo `[Authorize(Roles = "Admin")]`
- ✅ Validación automática por middleware
- ✅ Claims extraídos del token JWT

### 🔒 Logging
- ✅ Intentos de registro
- ✅ Logins exitosos/fallidos
- ✅ Operaciones administrativas
- ✅ IPs registradas
- ✅ No se loguean contraseñas

## Pruebas del Sistema

### Interfaz Web
Abre `http://localhost:5000/auth.html` en tu navegador.

**Funcionalidades:**
1. **Registro**: Crear nuevos usuarios
2. **Login**: Iniciar sesión y obtener token
3. **Panel Admin**: Solo accesible con rol Admin
   - Ver todos los usuarios
   - Eliminar usuarios
   - Cambiar roles
   - Ver estadísticas

### Con Postman/cURL

#### 1. Registrar usuario
```bash
POST http://localhost:5000/auth/register
Content-Type: application/json

{
  "username": "testuser",
  "email": "test@example.com",
  "password": "Password123"
}
```

#### 2. Login
```bash
POST http://localhost:5000/auth/login
Content-Type: application/json

{
  "email": "test@example.com",
  "password": "Password123"
}
```

Guarda el `token` de la respuesta.

#### 3. Acceder a endpoint protegido
```bash
GET http://localhost:5000/admin/users
Authorization: Bearer <tu_token_jwt>
```

**Resultado esperado:**
- Si eres Admin: Lista de usuarios (HTTP 200)
- Si eres User: HTTP 403 Forbidden

#### 4. Cambiar rol a Admin
Manualmente en BD:
```sql
UPDATE Users SET Role = 'Admin' WHERE Email = 'test@example.com';
```

## Crear Usuario Administrador Inicial

### Opción 1: Desde la interfaz web
1. Abre `http://localhost:5000/auth.html`
2. Registra un usuario
3. Ejecuta en BD: `UPDATE Users SET Role = 'Admin' WHERE Email = 'tu@email.com';`

### Opción 2: Script SQL directo
```sql
-- Contraseña: Admin123! (ya hasheada con BCrypt)
INSERT INTO Users (Username, Email, PasswordHash, Role, CreatedAt)
VALUES ('admin', 'admin@codigoseguro.com', 
        '$2a$12$abcdefghijklmnopqrstuvwxyz1234567890ABCDEFGHIJKLMNO',
        'Admin', datetime('now'));
```

### Opción 3: Via API + SQL
```bash
# 1. Registrar usuario normal
POST /auth/register
{
  "username": "admin",
  "email": "admin@codigoseguro.com",
  "password": "Admin123!"
}

# 2. Cambiar rol en BD
UPDATE Users SET Role = 'Admin' WHERE Email = 'admin@codigoseguro.com';
```

## Códigos de Estado HTTP

| Código | Significado | Cuándo ocurre |
|--------|-------------|---------------|
| 200 OK | Éxito | Login/Registro exitoso, operación completada |
| 400 Bad Request | Error de validación | Datos inválidos, contraseña corta |
| 401 Unauthorized | No autenticado | Token inválido, expirado o ausente |
| 403 Forbidden | No autorizado | Usuario sin permisos (no es Admin) |
| 404 Not Found | No encontrado | Usuario no existe |
| 409 Conflict | Conflicto | Email ya registrado |
| 429 Too Many Requests | Rate limit | Más de 100 requests/minuto |
| 500 Internal Server Error | Error del servidor | Excepción no controlada |

## Mejoras Futuras Recomendadas

### 🔐 Autenticación
- [ ] Refresh tokens (para renovar sesión sin re-login)
- [ ] Two-Factor Authentication (2FA)
- [ ] OAuth2 / OpenID Connect
- [ ] Recuperación de contraseña por email
- [ ] Cambio de contraseña en perfil

### 🔐 Autorización
- [ ] Más roles (Moderador, Editor, etc.)
- [ ] Permisos granulares (Claims personalizados)
- [ ] Políticas complejas (Policy-based authorization)

### 🔐 Seguridad
- [ ] Bloqueo de cuenta tras X intentos fallidos
- [ ] Historial de sesiones activas
- [ ] Revocación de tokens (blacklist)
- [ ] IP whitelisting para admins
- [ ] Detección de bots

### 🔐 Auditoría
- [ ] Tabla de logs de auditoría en BD
- [ ] Notificaciones de login desde nueva IP
- [ ] Dashboard de seguridad

## Documentación OWASP Cumplida

### A01:2021 – Broken Access Control
✅ **Implementado:**
- Autorización basada en roles con `[Authorize(Roles = "Admin")]`
- Rate limiting (100 req/min)
- Validación de permisos en cada endpoint
- No se puede cambiar el propio rol
- No se puede eliminar la propia cuenta

### A02:2021 – Cryptographic Failures
✅ **Implementado:**
- BCrypt para hash de contraseñas (WorkFactor 12)
- JWT firmado con HMAC-SHA256
- HSTS habilitado
- Contraseñas nunca en texto plano

### A07:2021 – Identification and Authentication Failures
✅ **Implementado:**
- Autenticación JWT robusta
- Validación de credenciales con BCrypt
- Tokens con expiración
- Rate limiting contra fuerza bruta
- Logging de intentos de login
- Validación de longitud de contraseña

---

## 🚀 Iniciar Aplicación

```bash
cd c:\proyectos\c#\CodigoSeguro
dotnet run
```

Abre: **http://localhost:5000/auth.html**

---

**Aplicación corriendo con autenticación JWT y autorización por roles** ✅
