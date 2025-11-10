# Script simple para crear usuario Admin
# Ejecutar: .\CreateAdminSimple.ps1

Write-Host "=== Crear Usuario Administrador - Versión Simple ===" -ForegroundColor Cyan
Write-Host ""
Write-Host "Este script te guiará para crear un usuario admin." -ForegroundColor Yellow
Write-Host ""

Write-Host "PASO 1: Registrar usuario" -ForegroundColor Green
Write-Host "--------------------------------" -ForegroundColor Gray
Write-Host "Ve a: http://localhost:5000/auth.html" -ForegroundColor White
Write-Host "Y registra un usuario con estos datos:" -ForegroundColor White
Write-Host ""
Write-Host "  Username: admin" -ForegroundColor Cyan
Write-Host "  Email: admin@codigoseguro.com" -ForegroundColor Cyan
Write-Host "  Password: Admin123!" -ForegroundColor Cyan
Write-Host ""
Write-Host "Presiona ENTER cuando hayas completado el registro..." -ForegroundColor Yellow
Read-Host

Write-Host "`nPASO 2: Actualizar rol a Admin" -ForegroundColor Green
Write-Host "--------------------------------" -ForegroundColor Gray
Write-Host "Ahora necesitas cambiar el rol del usuario en la base de datos." -ForegroundColor White
Write-Host ""
Write-Host "Opciones:" -ForegroundColor Yellow
Write-Host ""
Write-Host "A) Usar DB Browser for SQLite:" -ForegroundColor Cyan
Write-Host "   1. Descarga: https://sqlitebrowser.org/dl/" -ForegroundColor Gray
Write-Host "   2. Abre: CodigoSeguro.db" -ForegroundColor Gray
Write-Host "   3. Ve a la pestaña 'Execute SQL'" -ForegroundColor Gray
Write-Host "   4. Ejecuta: UPDATE Users SET Role = 'Admin' WHERE Email = 'admin@codigoseguro.com';" -ForegroundColor White
Write-Host ""
Write-Host "B) Usar sqlite3.exe:" -ForegroundColor Cyan
Write-Host "   1. Ejecuta: sqlite3 CodigoSeguro.db" -ForegroundColor Gray
Write-Host "   2. Ejecuta: UPDATE Users SET Role = 'Admin' WHERE Email = 'admin@codigoseguro.com';" -ForegroundColor White
Write-Host "   3. Ejecuta: .quit" -ForegroundColor Gray
Write-Host ""
Write-Host "C) Copiar y pegar este comando SQL:" -ForegroundColor Cyan
Write-Host ""
Write-Host "UPDATE Users SET Role = 'Admin' WHERE Email = 'admin@codigoseguro.com';" -ForegroundColor White -BackgroundColor DarkBlue
Write-Host ""

Write-Host "`nPASO 3: Hacer login como Admin" -ForegroundColor Green
Write-Host "--------------------------------" -ForegroundColor Gray
Write-Host "1. Ve a: http://localhost:5000/auth.html" -ForegroundColor White
Write-Host "2. Pestaña 'Iniciar Sesión'" -ForegroundColor White
Write-Host "3. Login con:" -ForegroundColor White
Write-Host "   Email: admin@codigoseguro.com" -ForegroundColor Cyan
Write-Host "   Password: Admin123!" -ForegroundColor Cyan
Write-Host "4. ¡Listo! Ahora puedes acceder al Panel Admin" -ForegroundColor Green
Write-Host ""
Write-Host "🎉 ¡Ya puedes gestionar usuarios desde el Panel Admin!" -ForegroundColor Green
