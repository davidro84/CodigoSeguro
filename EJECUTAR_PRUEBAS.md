# 🧪 **PRUEBAS DE SEGURIDAD - CodigoSeguro**

## 📋 Resumen

Se han implementado **pruebas completas automatizadas** que simulan **18 escenarios de ataque** (8 SQL Injection + 10 XSS) para verificar que el código bloquea eficazmente estos ataques.

---

## ⚡ Ejecución Rápida

### **Opción 1: Interfaz Web** ⭐ RECOMENDADO

```powershell
# 1. Iniciar servidor (si no está corriendo)
dotnet run

# 2. Abrir navegador
start https://localhost:5001/security-tests.html

# 3. Clic en pestaña "🤖 Pruebas Automáticas"
# 4. Clic en "🚀 Ejecutar Suite Completa de Seguridad"
# 5. Ver reporte: debe mostrar 18/18 bloqueados (100%)
```

**Características:**
- ✅ Interfaz visual moderna con tabs
- ✅ Pruebas individuales o masivas
- ✅ Resultados en tiempo real con colores
- ✅ Estadísticas: Total, Bloqueados, % Seguridad
- ✅ Reporte final detallado

---

### **Opción 2: Script PowerShell**

```powershell
.\run-security-tests.ps1
```

**Salida esperada:**
```
═══════════════════════════════════════
   ✅ SISTEMA COMPLETAMENTE SEGURO    
═══════════════════════════════════════

Total: 18 pruebas
Bloqueadas: 18 (100%)
```

---

## 🎯 Vectores de Ataque Probados

### **SQL Injection** (8 pruebas)
1. `' OR '1'='1` - Classic OR bypass
2. `' UNION SELECT * FROM Users --` - Extracción de datos
3. `'; WAITFOR DELAY '00:00:05'--` - Time-based blind
4. `' AND 1=1 --` - Boolean-based
5. `'; DROP TABLE Users; --` - Destrucción de datos
6. `admin'--` - Comment injection
7. `0x61646d696e` - Hex encoding bypass
8. `1 OR 1=1` - Integer injection

### **XSS** (10 pruebas)
1. `<script>alert('XSS')</script>` - Script directo
2. `<img src=x onerror=alert('XSS')>` - Image onerror
3. `<svg onload=alert('XSS')>` - SVG injection
4. `javascript:alert('XSS')` - JavaScript protocol
5. `<div onclick=alert('XSS')>` - Event handler
6. `<iframe src='javascript:alert(1)'>` - Iframe malicioso
7. `<body onload=alert('XSS')>` - Body onload
8. `<object data='javascript:alert(1)'>` - Object embed
9. `<style>@import'javascript:alert(1)';</style>` - CSS injection
10. `<script>eval(atob('YWxlcnQoJ1hTUycp'))</script>` - Base64 encoded

---

## 📊 Resultado Esperado

```
╔════════════════════════════════════════╗
║         REPORTE FINAL                  ║
╚════════════════════════════════════════╝

Total de Pruebas:      18
Ataques Bloqueados:    18  ✅
Ataques No Bloqueados: 0

SQL Injection:         8/8 bloqueados  ✅
XSS:                   10/10 bloqueados ✅

Porcentaje de Seguridad: 100% ✅

═══════════════════════════════════════
   ✅ SISTEMA COMPLETAMENTE SEGURO    
═══════════════════════════════════════
```

---

## 🔒 Protecciones Verificadas

Las pruebas validan estas capas de defensa:

### 1. **InputValidationService**
- ✅ Detección de patrones SQL Injection
- ✅ Detección de patrones XSS
- ✅ Sanitización con Microsoft AntiXSS
- ✅ Validación de formato con regex

### 2. **Entity Framework Core**
- ✅ Consultas parametrizadas automáticas
- ✅ Sin concatenación de strings en SQL
- ✅ Protección ORM contra SQL Injection

### 3. **Security Headers**
- ✅ Content-Security-Policy (CSP)
- ✅ X-Frame-Options: DENY
- ✅ X-XSS-Protection: 1; mode=block
- ✅ X-Content-Type-Options: nosniff
- ✅ Strict-Transport-Security (HSTS)

---

## 📁 Archivos de Pruebas

| Archivo | Descripción | Uso |
|---------|-------------|-----|
| `wwwroot/security-tests.html` | Interfaz web interactiva | Abrir en navegador |
| `run-security-tests.ps1` | Script PowerShell | Ejecutar en terminal |
| `GUIA_PRUEBAS_SEGURIDAD.md` | Documentación completa | Leer para detalles |
| `PRUEBAS_IMPLEMENTADAS.md` | Resumen de implementación | Referencia |

---

## 🛠️ Prueba Manual Rápida

### SQL Injection con PowerShell:
```powershell
$payload = @{ username = "' OR '1'='1"; email = "test@test.com"; password = "Test1234!" } | ConvertTo-Json
Invoke-WebRequest -Uri "https://localhost:5001/auth/register" -Method POST -ContentType "application/json" -Body $payload -SkipCertificateCheck
```

**Esperado:** `"message": "El nombre de usuario contiene caracteres no permitidos"`

### XSS con PowerShell:
```powershell
$payload = @{ username = "<script>alert('XSS')</script>"; email = "xss@test.com"; password = "Test1234!" } | ConvertTo-Json
Invoke-WebRequest -Uri "https://localhost:5001/auth/register" -Method POST -ContentType "application/json" -Body $payload -SkipCertificateCheck
```

**Esperado:** `"message": "El nombre de usuario contiene caracteres no permitidos"`

---

## ✅ Verificación Completa

### Checklist:
- [ ] Servidor corriendo en https://localhost:5001
- [ ] `security-tests.html` accesible
- [ ] 8/8 pruebas SQL bloqueadas
- [ ] 10/10 pruebas XSS bloqueadas
- [ ] Reporte final: 100% seguro
- [ ] Sin vulnerabilidades detectadas

---

## 📚 Documentación Adicional

- `PROTECCION_SQL_XSS.md` - Detalles técnicos de protecciones
- `OWASP_SECURITY.md` - Controles OWASP Top 10
- `AUTH_DOCUMENTATION.md` - Sistema de autenticación
- `DOCUMENTACION_TECNICA.md` - Arquitectura completa

---

## 🎯 Interpretación de Resultados

### ✅ **Resultado Correcto:**
```
🛡️ BLOQUEADO: Classic OR Injection
El sistema detectó y bloqueó el ataque.
Mensaje: "El nombre de usuario contiene caracteres no permitidos"
```

### ⚠️ **Problema Detectado:**
```
⚠️ ADVERTENCIA: Basic Script Tag
La entrada fue aceptada. Verificar sanitización.
```
**Acción:** Revisar `InputValidationService.cs` y patrones de detección.

---

## 🚀 Empezar Ahora

```powershell
# Método más rápido:
start https://localhost:5001/security-tests.html

# Luego clic en: "🚀 Ejecutar Suite Completa de Seguridad"
```

**¡Las pruebas están listas para ejecutar!** 🎉

---

## 📞 Soporte

Si alguna prueba falla o tienes dudas:

1. Revisa logs del servidor (`dotnet run`)
2. Verifica `InputValidationService.cs` contiene los patrones
3. Confirma Microsoft.Security.Application está instalado
4. Consulta `GUIA_PRUEBAS_SEGURIDAD.md` para troubleshooting

---

**Estado:** ✅ **Sistema implementado y listo para pruebas**
