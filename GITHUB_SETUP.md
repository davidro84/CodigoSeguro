# 🚀 GUÍA RÁPIDA: Subir a GitHub

## ⚡ Opción 1: Script Automatizado (RECOMENDADO)

```powershell
cd c:\proyectos\c#\CodigoSeguro
.\setup-github.ps1
```

El script te guiará paso a paso:
1. ✅ Verificará que Git esté instalado
2. ✅ Te pedirá crear el repositorio en GitHub
3. ✅ Inicializará Git localmente
4. ✅ Agregará todos los archivos
5. ✅ Creará el primer commit
6. ✅ Configurará el remoto
7. ✅ Subirá todo a GitHub

---

## 📋 Opción 2: Manual (Paso a Paso)

### 1. Crear Repositorio en GitHub

Ve a: https://github.com/new

**Configuración:**
- **Nombre:** `CodigoSeguro`
- **Descripción:** `Aplicación web segura ASP.NET Core con OWASP Top 10`
- **Visibilidad:** Pública o Privada
- **⚠️ NO marcar:** "Initialize with README"
- **⚠️ NO marcar:** "Add .gitignore"
- **⚠️ NO marcar:** "Choose a license"

Clic en **"Create repository"**

---

### 2. Inicializar Git Local

```powershell
cd c:\proyectos\c#\CodigoSeguro

# Inicializar repositorio
git init

# Agregar todos los archivos
git add .

# Crear primer commit
git commit -m "🎉 Initial commit: Aplicación web segura con OWASP Top 10"
```

---

### 3. Conectar con GitHub

Reemplaza `TU_USUARIO` con tu nombre de usuario de GitHub:

```powershell
# Configurar remoto
git remote add origin https://github.com/TU_USUARIO/CodigoSeguro.git

# Renombrar rama a main
git branch -M main

# Subir a GitHub
git push -u origin main
```

---

### 4. Verificar

Abre tu repositorio en:
```
https://github.com/TU_USUARIO/CodigoSeguro
```

Deberías ver:
- ✅ Todos los archivos subidos
- ✅ README.md mostrándose en la página principal
- ✅ Carpetas: Controllers, Services, Models, wwwroot, etc.
- ✅ Archivos de documentación (.md)

---

## 🔧 Configuración Post-Subida

### 1. Actualizar README.md

Edita `README.md` y reemplaza todas las instancias de `TU_USUARIO` con tu nombre de usuario real:

```powershell
# Buscar y reemplazar
(Get-Content README.md) -replace 'TU_USUARIO', 'tu-usuario-real' | Set-Content README.md

# Commit y push
git add README.md
git commit -m "📝 Actualizar username en README"
git push
```

---

### 2. Agregar Topics en GitHub

Ve a tu repositorio en GitHub → **Settings** → **Topics**

Agregar:
- `csharp`
- `aspnet-core`
- `security`
- `owasp`
- `jwt`
- `authentication`
- `sql-injection-prevention`
- `xss-protection`

---

### 3. Configurar About Section

En la página principal del repo, clic en **⚙️** (Settings) al lado de "About"

**Description:**
```
🛡️ Aplicación web segura ASP.NET Core 8.0 con controles OWASP Top 10, JWT, BCrypt, protección SQL Injection y XSS
```

**Website:** (opcional)
```
https://tu-usuario.github.io/CodigoSeguro
```

**Topics:** (ya agregados en paso anterior)

---

## 🔑 Autenticación con GitHub

Si GitHub te pide autenticación:

### Opción A: GitHub CLI (Recomendado)

```powershell
# Instalar GitHub CLI
winget install GitHub.cli

# Autenticar
gh auth login

# Seleccionar: GitHub.com → HTTPS → Yes → Login with browser
```

### Opción B: Personal Access Token

1. Ve a: https://github.com/settings/tokens
2. **Generate new token (classic)**
3. Nombre: `CodigoSeguro-Token`
4. Permisos: `repo` (marcar todo)
5. Generar y copiar el token
6. Cuando Git pida password, pega el token

### Opción C: SSH Keys

```powershell
# Generar key SSH
ssh-keygen -t ed25519 -C "tu-email@example.com"

# Copiar key pública
Get-Content ~/.ssh/id_ed25519.pub | clip

# Agregar en GitHub: Settings → SSH Keys → New SSH Key

# Cambiar remote a SSH
git remote set-url origin git@github.com:TU_USUARIO/CodigoSeguro.git
```

---

## 📦 Archivos Incluidos en el Repositorio

✅ **Código Fuente:**
- Controllers/ (AuthController, AdminController, SubmitController)
- Services/ (AuthService, InputValidationService)
- Models/ (User, ViewModels)
- Data/ (ApplicationDbContext)
- Repositories/ (UserRepository)

✅ **Frontend:**
- wwwroot/auth.html
- wwwroot/security-tests.html
- wwwroot/webform.html

✅ **Configuración:**
- appsettings.json
- CodigoSeguro.csproj
- CodigoSeguro.sln
- Program.cs
- GlobalUsings.cs

✅ **Documentación:**
- README.md
- PROTECCION_SQL_XSS.md
- AUTH_DOCUMENTATION.md
- OWASP_SECURITY.md
- DOCUMENTACION_TECNICA.md
- GUIA_PRUEBAS_SEGURIDAD.md
- EJECUTAR_PRUEBAS.md
- PRUEBAS_IMPLEMENTADAS.md
- IMPLEMENTATION_SUMMARY.md

✅ **Scripts:**
- setup-github.ps1 (este script)
- run-security-tests.ps1
- CreateAdmin.ps1
- CreateAdminSimple.ps1
- GenerateHash.ps1

✅ **Git:**
- .gitignore
- LICENSE

---

## ❌ Archivos EXCLUIDOS (por .gitignore)

Los siguientes archivos NO se suben (por seguridad):
- ❌ bin/ y obj/ (archivos compilados)
- ❌ *.db (base de datos SQLite)
- ❌ .vs/ y .vscode/ (configuración local)
- ❌ appsettings.Development.json (config local)
- ❌ *.pfx y *.p12 (certificados)

---

## 🔄 Comandos Git Útiles

```powershell
# Ver estado
git status

# Ver cambios
git diff

# Agregar archivos
git add .
git add archivo.cs  # archivo específico

# Crear commit
git commit -m "Descripción del cambio"

# Ver historial
git log --oneline

# Subir cambios
git push

# Descargar cambios
git pull

# Ver remoto
git remote -v

# Crear rama
git checkout -b feature/nueva-funcionalidad

# Cambiar de rama
git checkout main
```

---

## 🚀 Flujo de Trabajo Normal

Después de la subida inicial, para hacer cambios:

```powershell
# 1. Hacer cambios en el código
# ... editar archivos ...

# 2. Ver qué cambió
git status

# 3. Agregar cambios
git add .

# 4. Crear commit descriptivo
git commit -m "✨ Agregar nueva funcionalidad X"

# 5. Subir a GitHub
git push
```

---

## 🎯 Mensajes de Commit Recomendados

Usa emojis para claridad:

```
🎉 Initial commit
✨ Agregar nueva funcionalidad
🐛 Corregir bug
📝 Actualizar documentación
🔒 Mejorar seguridad
⚡ Mejorar rendimiento
🎨 Mejorar formato del código
♻️ Refactorizar código
🔧 Cambiar configuración
🧪 Agregar tests
```

---

## ✅ Checklist Final

Antes de compartir tu repositorio:

- [ ] Todos los archivos subidos correctamente
- [ ] README.md actualizado con tu username
- [ ] Topics agregados en GitHub
- [ ] Descripción configurada en "About"
- [ ] Sin archivos sensibles (contraseñas, tokens)
- [ ] .gitignore funcionando correctamente
- [ ] LICENSE incluida
- [ ] Documentación completa visible

---

## 🌐 Hacer Público tu Repositorio

Si creaste el repo como privado y quieres hacerlo público:

1. Ve a: Settings del repositorio
2. Scroll hasta **Danger Zone**
3. **Change visibility** → **Change to public**
4. Confirmar

---

## 📞 Problemas Comunes

### "remote: Repository not found"
- Verifica que el repo existe en GitHub
- Verifica que tu username es correcto en la URL

### "Permission denied"
- Configura autenticación (token o SSH)
- Verifica que tienes permisos en el repositorio

### "fatal: refusing to merge unrelated histories"
```powershell
git pull origin main --allow-unrelated-histories
```

### Archivos grandes bloqueados
- GitHub tiene límite de 100MB por archivo
- Usa Git LFS para archivos grandes

---

## 🎉 ¡Listo!

Tu proyecto ahora está en GitHub y listo para:
- ✅ Compartir con otros
- ✅ Colaborar en equipo
- ✅ Mostrar en tu portafolio
- ✅ Recibir contribuciones
- ✅ Versionar tu código

**URL del repositorio:**
```
https://github.com/TU_USUARIO/CodigoSeguro
```

---

**¡Felicitaciones! 🎊 Tu aplicación segura está en GitHub.**
