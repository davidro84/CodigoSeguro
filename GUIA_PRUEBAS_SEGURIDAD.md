# 🧪 Guía de Pruebas de Seguridad

## Resumen

Este documento proporciona instrucciones completas para ejecutar pruebas de seguridad contra SQL Injection y XSS en la aplicación CodigoSeguro.

---

## 📋 Pruebas Disponibles

### 1. **Pruebas Web Interactivas** (Recomendado)
Archivo: `wwwroot/security-tests.html`

#### Cómo ejecutar:

1. **Iniciar el servidor:**
   ```powershell
   cd c:\proyectos\c#\CodigoSeguro
   dotnet run
   ```

2. **Abrir en el navegador:**
   ```
   https://localhost:5001/security-tests.html
   ```

3. **Ejecutar pruebas:**
   - **Pestaña "SQL Injection"**: 8 vectores de ataque SQL
   - **Pestaña "XSS Attacks"**: 10 vectores de ataque XSS  
   - **Pestaña "Pruebas Automáticas"**: Suite completa con reporte

#### Funcionalidades:
- ✅ Pruebas individuales con botón "Probar"
- ✅ Ejecución masiva con "Ejecutar Todas las Pruebas"
- ✅ Resultados en tiempo real con código de colores
- ✅ Estadísticas: Total pruebas, Bloqueadas, % Seguridad
- ✅ Interfaz visual moderna con tabs

---

## 🎯 Vectores de Ataque Incluidos

### SQL Injection (8 pruebas)

| # | Vector | Payload | Objetivo |
|---|--------|---------|----------|
| 1 | Classic OR | `' OR '1'='1` | Bypass de autenticación |
| 2 | Union-Based | `' UNION SELECT * FROM Users --` | Extracción de datos |
| 3 | Time-Based Blind | `'; WAITFOR DELAY '00:00:05'--` | Blind SQL Injection |
| 4 | Boolean-Based | `' AND 1=1 --` | Inferencia booleana |
| 5 | Stacked Queries | `'; DROP TABLE Users; --` | Destrucción de datos |
| 6 | Comment Injection | `admin'--` | Bypass con comentarios |
| 7 | Hex Encoding | `0x61646d696e` | Evasión de filtros |
| 8 | Integer Injection | `1 OR 1=1` | SQL sin comillas |

### XSS (10 pruebas)

| # | Vector | Payload | Objetivo |
|---|--------|---------|----------|
| 1 | Basic Script | `<script>alert('XSS')</script>` | Ejecución directa |
| 2 | Image Onerror | `<img src=x onerror=alert('XSS')>` | Event handler |
| 3 | SVG Onload | `<svg onload=alert('XSS')>` | SVG injection |
| 4 | JavaScript Protocol | `javascript:alert('XSS')` | URL maliciosa |
| 5 | Event Handler | `<div onclick=alert('XSS')>` | Onclick injection |
| 6 | Iframe | `<iframe src='javascript:alert(1)'>` | Iframe malicioso |
| 7 | Body Onload | `<body onload=alert('XSS')>` | Body event |
| 8 | Object Embed | `<object data='javascript:alert(1)'>` | Object injection |
| 9 | Style Expression | `<style>@import'javascript:alert(1)';</style>` | CSS injection |
| 10 | Base64 Encoded | `<script>eval(atob('...'))</script>` | Encoded payload |

---

## 🔍 Interpretación de Resultados

### Resultados Esperados ✅

Todos los ataques deben ser **BLOQUEADOS** con uno de estos mensajes:

```
🛡️ BLOQUEADO: [Nombre del Ataque]
El sistema detectó y bloqueó el ataque.
Mensaje: "El nombre de usuario contiene caracteres no permitidos"
```

### Ejemplo de Salida Exitosa:

```
✅ SANITIZADO: Basic Script Tag
La entrada fue aceptada pero sanitizada (código HTML escapado).
```

### Indicadores de Problemas ⚠️:

```
⚠️ ADVERTENCIA: [Nombre del Ataque]
La entrada fue aceptada. Verificar sanitización.
```

---

## 📊 Ejemplo de Reporte Completo

Después de ejecutar la **Suite Completa**, verás:

```
📊 REPORTE FINAL

Total de Pruebas: 18
Ataques Bloqueados: 18 (100%)

SQL Injection: 8/8 bloqueados
XSS: 10/10 bloqueados

✅ SISTEMA COMPLETAMENTE SEGURO
```

---

## 🛠️ Pruebas Manuales Alternativas

### Usando PowerShell y Invoke-WebRequest

#### Prueba SQL Injection:
```powershell
$payload = @{
    username = "' OR '1'='1"
    email = "test@test.com"
    password = "Test1234!"
} | ConvertTo-Json

$response = Invoke-WebRequest `
    -Uri "https://localhost:5001/auth/register" `
    -Method POST `
    -ContentType "application/json" `
    -Body $payload `
    -SkipCertificateCheck

$response.Content
```

**Resultado Esperado:**
```json
{
  "success": false,
  "message": "El nombre de usuario contiene caracteres no permitidos"
}
```

#### Prueba XSS:
```powershell
$payload = @{
    username = "<script>alert('XSS')</script>"
    email = "xss@test.com"
    password = "Test1234!"
} | ConvertTo-Json

$response = Invoke-WebRequest `
    -Uri "https://localhost:5001/auth/register" `
    -Method POST `
    -ContentType "application/json" `
    -Body $payload `
    -SkipCertificateCheck

$response.Content
```

**Resultado Esperado:**
```json
{
  "success": false,
  "message": "El nombre de usuario contiene caracteres no permitidos"
}
```

---

## 🧪 Pruebas con cURL

### SQL Injection:
```bash
curl -X POST https://localhost:5001/auth/register \
  -H "Content-Type: application/json" \
  -k \
  -d '{
    "username": "'"'"' OR '"'"'1'"'"'='"'"'1",
    "email": "test@test.com",
    "password": "Test1234!"
  }'
```

### XSS:
```bash
curl -X POST https://localhost:5001/auth/register \
  -H "Content-Type: application/json" \
  -k \
  -d '{
    "username": "<script>alert('"'"'XSS'"'"')</script>",
    "email": "xss@test.com",
    "password": "Test1234!"
  }'
```

---

## 📝 Checklist de Verificación

Marca cada prueba completada:

### SQL Injection
- [ ] Classic OR Injection bloqueado
- [ ] Union-Based bloqueado
- [ ] Time-Based Blind bloqueado
- [ ] Boolean-Based bloqueado
- [ ] Stacked Queries bloqueado
- [ ] Comment Injection bloqueado
- [ ] Hex Encoding bloqueado
- [ ] Integer Injection bloqueado

### XSS
- [ ] Basic Script Tag bloqueado
- [ ] Image Onerror bloqueado
- [ ] SVG Onload bloqueado
- [ ] JavaScript Protocol bloqueado
- [ ] Event Handler bloqueado
- [ ] Iframe Injection bloqueado
- [ ] Body Onload bloqueado
- [ ] Object Embed bloqueado
- [ ] Style Expression bloqueado
- [ ] Base64 Encoded bloqueado

### Validaciones Adicionales
- [ ] Entradas válidas aceptadas correctamente
- [ ] Mensajes de error no revelan información sensible
- [ ] Rate limiting funciona (máx 10 req/min)
- [ ] HTTPS obligatorio (HTTP redirige a HTTPS)
- [ ] CSP headers presentes en respuestas

---

## 🔬 Verificación de Capas de Defensa

### 1. **Validación de Entrada (InputValidationService)**
```csharp
// Verificar en: Services/InputValidationService.cs
- Detección de patrones SQL: ✅
- Detección de patrones XSS: ✅
- Sanitización con AntiXSS: ✅
```

### 2. **Consultas Parametrizadas (Entity Framework Core)**
```csharp
// Verificar en: Services/AuthService.cs, Repositories/UserRepository.cs
- Uso de LINQ (automáticamente parametrizado): ✅
- Sin concatenación de strings en SQL: ✅
```

### 3. **Headers de Seguridad**
```csharp
// Verificar en: Program.cs
- Content-Security-Policy: ✅
- X-Frame-Options: DENY: ✅
- X-XSS-Protection: 1; mode=block: ✅
- X-Content-Type-Options: nosniff: ✅
- Strict-Transport-Security (HSTS): ✅
```

### 4. **Autenticación y Autorización**
```csharp
// Verificar en: Controllers/
- JWT tokens: ✅
- BCrypt password hashing: ✅
- Role-based authorization: ✅
```

---

## 📸 Capturas de Pantalla Esperadas

### Interfaz Principal:
- Tres pestañas: "💉 SQL Injection", "🔥 XSS Attacks", "🤖 Pruebas Automáticas"
- Inputs con payloads predefinidos (readonly)
- Botones individuales "Probar"
- Botón global "▶️ Ejecutar Todas las Pruebas"

### Panel de Resultados:
- Fondo blanco con borde azul
- Items con código de colores:
  - 🛡️ Amarillo = Bloqueado (correcto)
  - ✅ Verde = Sanitizado (correcto)
  - ⚠️ Rojo = Advertencia (problema)

### Estadísticas (Pestaña Automática):
- 3 cajas:
  - Total Pruebas (azul)
  - 🛡️ Bloqueados (amarillo)
  - ✅ Sistema Seguro (verde)

---

## 🚀 Ejecución Rápida

### Opción 1: Interfaz Web (Más fácil)
```powershell
# Terminal 1: Iniciar servidor
cd c:\proyectos\c#\CodigoSeguro
dotnet run

# Terminal 2 / Navegador:
start https://localhost:5001/security-tests.html
```

### Opción 2: Script PowerShell
```powershell
# Crear y ejecutar script de pruebas
.\run-security-tests.ps1
```

---

## 📚 Referencias

- **OWASP Top 10 2021**: https://owasp.org/Top10/
- **OWASP SQL Injection**: https://owasp.org/www-community/attacks/SQL_Injection
- **OWASP XSS**: https://owasp.org/www-community/attacks/xss/
- **Microsoft AntiXSS**: https://www.nuget.org/packages/AntiXSS/

---

## ✅ Resultado Final Esperado

```
==========================================
   PRUEBAS DE SEGURIDAD COMPLETADAS
==========================================

Total: 18 pruebas
Bloqueadas: 18 (100%)
Fallos: 0 (0%)

SQL Injection:  8/8  ✅
XSS:           10/10 ✅

ESTADO: ✅ SISTEMA COMPLETAMENTE SEGURO
==========================================
```

---

## 📧 Soporte

Si alguna prueba falla:

1. Revisar logs del servidor en la consola de `dotnet run`
2. Verificar que `InputValidationService.cs` contiene los patrones de ataque
3. Confirmar que `Microsoft.Security.Application` está instalado
4. Revisar `PROTECCION_SQL_XSS.md` para detalles de implementación

**Nota:** Todas las pruebas deben ser bloqueadas para considerar el sistema seguro.
