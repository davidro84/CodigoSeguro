# 🛡️ CodigoSeguro - Aplicación Web Segura ASP.NET Core

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![Security](https://img.shields.io/badge/Security-OWASP%20Top%2010-green)](https://owasp.org/Top10/)
[![License](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

**CodigoSeguro** es una aplicación web ASP.NET Core 8.0 diseñada con las mejores prácticas de seguridad, implementando controles completos contra las vulnerabilidades más críticas según OWASP Top 10 2021.

---

## 🌟 Características Principales

- 🔒 **Autenticación JWT** con tokens firmados HMAC-SHA256
- 🔑 **Hashing de Contraseñas** con BCrypt (WorkFactor 12)
- 🛡️ **Protección SQL Injection** via Entity Framework Core (consultas parametrizadas)
- 🔥 **Protección XSS** con Microsoft AntiXSS + CSP Headers
- 👤 **Autorización Basada en Roles** (Admin/User)
- ⚡ **Rate Limiting** (100 req/min global, 10 req/min por endpoint)
- 🔐 **HTTPS Obligatorio** con HSTS
- 📊 **Headers de Seguridad** (CSP, X-Frame-Options, X-XSS-Protection)
- 🧪 **Suite de Pruebas de Seguridad** (18 vectores de ataque)

---

## 🚀 Inicio Rápido

### Prerrequisitos

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Git](https://git-scm.com/)

### Instalación

```bash
# 1. Clonar el repositorio
git clone https://github.com/TU_USUARIO/CodigoSeguro.git
cd CodigoSeguro

# 2. Restaurar dependencias
dotnet restore

# 3. Crear certificado HTTPS de desarrollo
dotnet dev-certs https --trust

# 4. Ejecutar la aplicación
dotnet run
```

La aplicación estará disponible en:
- **HTTPS:** https://localhost:5001
- **HTTP:** http://localhost:5000 (redirige a HTTPS)

---

## 📋 Estructura del Proyecto

```
CodigoSeguro/
├── Controllers/          # Controladores API
│   ├── AuthController.cs      # Registro y Login
│   ├── AdminController.cs     # Panel Admin (requiere rol Admin)
│   └── SubmitController.cs    # Envío de formularios
├── Services/             # Lógica de negocio
│   ├── AuthService.cs         # JWT + BCrypt
│   └── InputValidationService.cs  # Validación SQL/XSS
├── Models/               # Modelos de datos
│   ├── User.cs               # Modelo de usuario
│   └── ViewModels/           # DTOs
├── Data/                 # Base de datos
│   └── ApplicationDbContext.cs
├── wwwroot/              # Frontend
│   ├── auth.html             # Interfaz de autenticación
│   ├── security-tests.html   # Suite de pruebas
│   └── webform.html          # Formulario
└── *.md                  # Documentación
```

---

## 🔐 Seguridad OWASP Top 10

| Vulnerabilidad | Control | Estado |
|----------------|---------|--------|
| A01: Broken Access Control | JWT + Roles | ✅ |
| A02: Cryptographic Failures | BCrypt + HTTPS | ✅ |
| A03: Injection | Parametrizadas + Validación | ✅ |
| A04: Insecure Design | Arquitectura segura | ✅ |
| A05: Security Misconfiguration | Headers + CSP | ✅ |
| A07: Authentication Failures | JWT + Rate Limiting | ✅ |
| A08: Data Integrity Failures | Validación entrada | ✅ |

**Ver documentación completa:** [`OWASP_SECURITY.md`](OWASP_SECURITY.md)

---

## 🧪 Pruebas de Seguridad

### Interfaz Web (Recomendado)

```bash
# 1. Iniciar servidor
dotnet run

# 2. Abrir navegador
start https://localhost:5001/security-tests.html

# 3. Ejecutar "Suite Completa de Seguridad"
```

**Resultado esperado:** 18/18 ataques bloqueados (100%)

### Script PowerShell

```powershell
.\run-security-tests.ps1
```

**Vectores probados:**
- ✅ 8 ataques SQL Injection
- ✅ 10 ataques XSS

**Documentación:** [`GUIA_PRUEBAS_SEGURIDAD.md`](GUIA_PRUEBAS_SEGURIDAD.md)

---

## 📚 API Endpoints

### Autenticación (Público)

#### `POST /auth/register`
```json
{
  "username": "usuario",
  "email": "usuario@example.com",
  "password": "Password123!"
}
```

#### `POST /auth/login`
```json
{
  "email": "usuario@example.com",
  "password": "Password123!"
}
```

**Response:**
```json
{
  "success": true,
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": { "username": "usuario", "role": "User" }
}
```

### Administración (Requiere rol Admin)

- `GET /admin/users` - Listar usuarios
- `DELETE /admin/users/{id}` - Eliminar usuario
- `PUT /admin/users/{id}/role` - Cambiar rol
- `GET /admin/stats` - Estadísticas

**Autenticación:** Header `Authorization: Bearer {token}`

---

## ⚙️ Configuración

### appsettings.json

```json
{
  "Jwt": {
    "SecretKey": "tu-clave-secreta-minimo-32-caracteres",
    "Issuer": "CodigoSeguro",
    "Audience": "CodigoSeguroClients",
    "ExpirationMinutes": 60
  }
}
```

⚠️ **Producción:** Usar variables de entorno para secretos

---

## 🛠️ Desarrollo

### Crear Usuario Admin

```powershell
.\CreateAdmin.ps1
```

### Watch Mode

```bash
dotnet watch run
```

### Limpiar Base de Datos

```bash
rm CodigoSeguro.db
dotnet run
```

---

## 📖 Documentación

- 📄 [**PROTECCION_SQL_XSS.md**](PROTECCION_SQL_XSS.md) - Protecciones técnicas
- 📄 [**AUTH_DOCUMENTATION.md**](AUTH_DOCUMENTATION.md) - Sistema JWT
- 📄 [**DOCUMENTACION_TECNICA.md**](DOCUMENTACION_TECNICA.md) - Arquitectura
- 📄 [**EJECUTAR_PRUEBAS.md**](EJECUTAR_PRUEBAS.md) - Guía de pruebas

---

## 🔒 Capas de Defensa

```
Cliente
  ↓
🔒 HTTPS + HSTS
  ↓
📊 Security Headers (CSP, X-Frame-Options)
  ↓
⏱️ Rate Limiting
  ↓
🔑 JWT Authentication
  ↓
🛡️ Input Validation (SQL + XSS)
  ↓
💾 Entity Framework Core (Parametrizadas)
  ↓
🗄️ SQLite Database
```

---

## 🧩 Dependencias

```xml
<PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="8.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="8.0.0" />
<PackageReference Include="BCrypt.Net-Next" Version="4.0.3" />
<PackageReference Include="AntiXSS" Version="4.3.0" />
```

---

## 🚧 Roadmap

- [ ] 2FA (Two-Factor Authentication)
- [ ] Reset de contraseña por email
- [ ] Refresh tokens
- [ ] Logs de auditoría
- [ ] CAPTCHA
- [ ] Dockerización
- [ ] CI/CD con GitHub Actions

---

## 🤝 Contribuciones

1. Fork el proyecto
2. Crea una rama (`git checkout -b feature/AmazingFeature`)
3. Commit (`git commit -m 'Add AmazingFeature'`)
4. Push (`git push origin feature/AmazingFeature`)
5. Abre un Pull Request

---

## 📝 Licencia

MIT License - Ver archivo `LICENSE`

---

## 📊 Estado

![Security Tests](https://img.shields.io/badge/security%20tests-18%2F18%20passing-success)
![OWASP](https://img.shields.io/badge/OWASP-Top%2010%20compliant-green)

---

**⭐ Si te resulta útil, dale una estrella en GitHub ⭐**
