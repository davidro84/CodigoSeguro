# Script para inicializar Git y subir a GitHub
# Ejecutar: .\setup-github.ps1

Write-Host "╔════════════════════════════════════════════════╗" -ForegroundColor Cyan
Write-Host "║  CONFIGURACIÓN DE REPOSITORIO GITHUB          ║" -ForegroundColor Cyan
Write-Host "║  CodigoSeguro - Aplicación Web Segura         ║" -ForegroundColor Cyan
Write-Host "╚════════════════════════════════════════════════╝" -ForegroundColor Cyan
Write-Host ""

# Verificar si Git está instalado
try {
    $gitVersion = git --version
    Write-Host "✅ Git detectado: $gitVersion" -ForegroundColor Green
} catch {
    Write-Host "❌ Git no está instalado." -ForegroundColor Red
    Write-Host "   Descarga Git desde: https://git-scm.com/" -ForegroundColor Yellow
    exit 1
}

Write-Host ""
Write-Host "════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host "  PASO 1: CREAR REPOSITORIO EN GITHUB" -ForegroundColor Yellow
Write-Host "════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host ""
Write-Host "Ve a GitHub y crea un nuevo repositorio:" -ForegroundColor White
Write-Host "  1. Abre: https://github.com/new" -ForegroundColor Cyan
Write-Host "  2. Nombre: CodigoSeguro" -ForegroundColor Cyan
Write-Host "  3. Descripción: Aplicación web segura ASP.NET Core" -ForegroundColor Cyan
Write-Host "  4. Visibilidad: Pública o Privada (tu elección)" -ForegroundColor Cyan
Write-Host "  5. NO inicialices con README, .gitignore o licencia" -ForegroundColor Red
Write-Host "  6. Clic en 'Create repository'" -ForegroundColor Cyan
Write-Host ""

$continue = Read-Host "¿Ya creaste el repositorio en GitHub? (S/N)"
if ($continue -ne "S" -and $continue -ne "s") {
    Write-Host "Crea el repositorio y vuelve a ejecutar este script." -ForegroundColor Yellow
    exit 0
}

Write-Host ""
$githubUsername = Read-Host "Ingresa tu nombre de usuario de GitHub"
Write-Host ""

$repoUrl = "https://github.com/$githubUsername/CodigoSeguro.git"

Write-Host "════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host "  PASO 2: INICIALIZAR REPOSITORIO LOCAL" -ForegroundColor Yellow
Write-Host "════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host ""

# Verificar si ya existe .git
if (Test-Path ".git") {
    Write-Host "⚠️  Ya existe un repositorio Git en esta carpeta." -ForegroundColor Yellow
    $reinit = Read-Host "¿Deseas reinicializarlo? (S/N)"
    if ($reinit -eq "S" -or $reinit -eq "s") {
        Remove-Item -Recurse -Force .git
        Write-Host "✅ Repositorio anterior eliminado" -ForegroundColor Green
    } else {
        Write-Host "Usando repositorio existente..." -ForegroundColor Yellow
    }
}

# Inicializar Git
if (-not (Test-Path ".git")) {
    Write-Host "Inicializando repositorio Git..." -ForegroundColor Cyan
    git init
    Write-Host "✅ Repositorio inicializado" -ForegroundColor Green
}

Write-Host ""
Write-Host "════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host "  PASO 3: AGREGAR ARCHIVOS" -ForegroundColor Yellow
Write-Host "════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host ""

Write-Host "Agregando archivos al staging..." -ForegroundColor Cyan
git add .

Write-Host "✅ Archivos agregados" -ForegroundColor Green

# Mostrar archivos que se van a subir
Write-Host ""
Write-Host "Archivos preparados para commit:" -ForegroundColor White
git status --short | ForEach-Object { Write-Host "  $_" -ForegroundColor Gray }

Write-Host ""
Write-Host "════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host "  PASO 4: PRIMER COMMIT" -ForegroundColor Yellow
Write-Host "════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host ""

$commitMessage = "🎉 Initial commit: Aplicación web segura con OWASP Top 10

- Autenticación JWT con BCrypt
- Protección SQL Injection (Entity Framework)
- Protección XSS (Microsoft AntiXSS)
- Rate Limiting y Security Headers
- Suite de pruebas de seguridad (18 vectores)
- Documentación completa"

Write-Host "Creando commit..." -ForegroundColor Cyan
git commit -m $commitMessage

Write-Host "✅ Commit creado" -ForegroundColor Green

Write-Host ""
Write-Host "════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host "  PASO 5: CONFIGURAR REMOTO" -ForegroundColor Yellow
Write-Host "════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host ""

Write-Host "Configurando remoto: $repoUrl" -ForegroundColor Cyan

# Eliminar remote existente si existe
$existingRemote = git remote get-url origin 2>$null
if ($existingRemote) {
    git remote remove origin
    Write-Host "Remote anterior eliminado" -ForegroundColor Yellow
}

git remote add origin $repoUrl
Write-Host "✅ Remoto configurado" -ForegroundColor Green

Write-Host ""
Write-Host "════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host "  PASO 6: RENOMBRAR RAMA A 'main'" -ForegroundColor Yellow
Write-Host "════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host ""

$currentBranch = git branch --show-current
if ($currentBranch -ne "main") {
    Write-Host "Renombrando rama de '$currentBranch' a 'main'..." -ForegroundColor Cyan
    git branch -M main
    Write-Host "✅ Rama renombrada a 'main'" -ForegroundColor Green
} else {
    Write-Host "✅ Ya estás en la rama 'main'" -ForegroundColor Green
}

Write-Host ""
Write-Host "════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host "  PASO 7: SUBIR A GITHUB" -ForegroundColor Yellow
Write-Host "════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host ""

Write-Host "Subiendo a GitHub..." -ForegroundColor Cyan
Write-Host "URL: $repoUrl" -ForegroundColor Gray
Write-Host ""

try {
    git push -u origin main
    Write-Host ""
    Write-Host "╔════════════════════════════════════════════════╗" -ForegroundColor Green
    Write-Host "║            ✅ ¡ÉXITO TOTAL!                    ║" -ForegroundColor Green
    Write-Host "╚════════════════════════════════════════════════╝" -ForegroundColor Green
    Write-Host ""
    Write-Host "Tu repositorio está disponible en:" -ForegroundColor White
    Write-Host "  🔗 https://github.com/$githubUsername/CodigoSeguro" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "Próximos pasos:" -ForegroundColor Yellow
    Write-Host "  1. Ve a GitHub y verifica que todo esté subido" -ForegroundColor White
    Write-Host "  2. Edita README.md y reemplaza 'TU_USUARIO' con '$githubUsername'" -ForegroundColor White
    Write-Host "  3. Considera agregar topics en GitHub: csharp, aspnet-core, security, owasp" -ForegroundColor White
    Write-Host "  4. Activa GitHub Pages si quieres documentación online" -ForegroundColor White
    Write-Host ""
    Write-Host "Comandos Git útiles:" -ForegroundColor Yellow
    Write-Host "  git status         # Ver estado" -ForegroundColor Gray
    Write-Host "  git add .          # Agregar cambios" -ForegroundColor Gray
    Write-Host "  git commit -m ''   # Crear commit" -ForegroundColor Gray
    Write-Host "  git push           # Subir a GitHub" -ForegroundColor Gray
    Write-Host ""
} catch {
    Write-Host ""
    Write-Host "╔════════════════════════════════════════════════╗" -ForegroundColor Red
    Write-Host "║            ⚠️ ERROR AL SUBIR                   ║" -ForegroundColor Red
    Write-Host "╚════════════════════════════════════════════════╝" -ForegroundColor Red
    Write-Host ""
    Write-Host "Posibles causas:" -ForegroundColor Yellow
    Write-Host "  1. El repositorio en GitHub no existe" -ForegroundColor White
    Write-Host "  2. No tienes permisos de escritura" -ForegroundColor White
    Write-Host "  3. Necesitas autenticarte con GitHub" -ForegroundColor White
    Write-Host ""
    Write-Host "Soluciones:" -ForegroundColor Yellow
    Write-Host "  1. Verifica que el repositorio existe en GitHub" -ForegroundColor White
    Write-Host "  2. Configura autenticación:" -ForegroundColor White
    Write-Host "     - Token: git config --global credential.helper manager" -ForegroundColor Cyan
    Write-Host "     - SSH: git remote set-url origin git@github.com:$githubUsername/CodigoSeguro.git" -ForegroundColor Cyan
    Write-Host "  3. Intenta push manual:" -ForegroundColor White
    Write-Host "     git push -u origin main" -ForegroundColor Cyan
    Write-Host ""
}

Write-Host "Presiona cualquier tecla para salir..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
