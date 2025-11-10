# Script para crear usuario administrador inicial
# Ejecutar con: .\create-admin.ps1

$adminUsername = "admin"
$adminEmail = "admin@codigoseguro.com"
$adminPassword = "Admin123!"

Write-Host "=== Crear Usuario Administrador ===" -ForegroundColor Cyan
Write-Host ""
Write-Host "Este script creará un usuario con rol de Admin para probar el sistema."
Write-Host ""
Write-Host "Datos del administrador:" -ForegroundColor Yellow
Write-Host "Username: $adminUsername"
Write-Host "Email: $adminEmail"
Write-Host "Password: $adminPassword"
Write-Host ""

# Hacer petición de registro con rol Admin
$body = @{
    username = $adminUsername
    email = $adminEmail
    password = $adminPassword
} | ConvertTo-Json

try {
    $response = Invoke-RestMethod -Uri "http://localhost:5000/auth/register" `
        -Method POST `
        -ContentType "application/json" `
        -Body $body

    if ($response.success) {
        Write-Host "✅ Usuario Admin creado exitosamente!" -ForegroundColor Green
        Write-Host ""
        Write-Host "Token JWT generado:" -ForegroundColor Yellow
        Write-Host $response.token
        Write-Host ""
        Write-Host "Usuario:" -ForegroundColor Yellow
        Write-Host "  ID: $($response.user.userID)"
        Write-Host "  Username: $($response.user.username)"
        Write-Host "  Email: $($response.user.email)"
        Write-Host "  Role: $($response.user.role)"
        Write-Host ""
        Write-Host "⚠️ IMPORTANTE: Ahora debes cambiar el rol a 'Admin' manualmente en la base de datos." -ForegroundColor Red
        Write-Host ""
        Write-Host "Ejecuta este comando SQL:" -ForegroundColor Yellow
        Write-Host "UPDATE Users SET Role = 'Admin' WHERE Email = '$adminEmail';" -ForegroundColor White
    }
    else {
        Write-Host "❌ Error: $($response.message)" -ForegroundColor Red
        if ($response.errors) {
            foreach ($error in $response.errors.GetEnumerator()) {
                Write-Host "  $($error.Key): $($error.Value)" -ForegroundColor Red
            }
        }
    }
}
catch {
    Write-Host "❌ Error al conectar con el servidor: $_" -ForegroundColor Red
    Write-Host ""
    Write-Host "Asegúrate de que el servidor esté corriendo en http://localhost:5000" -ForegroundColor Yellow
}
