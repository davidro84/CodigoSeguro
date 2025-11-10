# Script para generar hash BCrypt de una contraseña
# Uso: .\GenerateHash.ps1

Write-Host "=== Generador de Hash BCrypt ===" -ForegroundColor Cyan
Write-Host ""

$password = Read-Host "Ingresa la contraseña que deseas hashear" -AsSecureString
$plainPassword = [Runtime.InteropServices.Marshal]::PtrToStringAuto(
    [Runtime.InteropServices.Marshal]::SecureStringToBSTR($password)
)

Write-Host ""
Write-Host "Generando hash..." -ForegroundColor Yellow
Write-Host ""

# Compilar y ejecutar código C# inline
Add-Type -Path "C:\proyectos\c#\CodigoSeguro\bin\Debug\net8.0\BCrypt.Net-Next.dll"

$hash = [BCrypt.Net.BCrypt]::HashPassword($plainPassword, 12)

Write-Host "Hash generado:" -ForegroundColor Green
Write-Host $hash
Write-Host ""
Write-Host "SQL para insertar usuario admin:" -ForegroundColor Cyan
Write-Host ""
Write-Host "DELETE FROM Users WHERE Email = 'admin@codigoseguro.com';" -ForegroundColor White
Write-Host "INSERT INTO Users (Username, Email, PasswordHash, Role, CreatedAt)" -ForegroundColor White
Write-Host "VALUES ('admin', 'admin@codigoseguro.com', '$hash', 'Admin', datetime('now'));" -ForegroundColor White
Write-Host ""
