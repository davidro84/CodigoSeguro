# Script PowerShell para crear usuario administrador
# Ejecutar: .\CreateAdmin.ps1

Write-Host "=== Crear Usuario Administrador ===" -ForegroundColor Cyan
Write-Host ""

# Verificar que la BD existe
$dbPath = "CodigoSeguro.db"
if (-not (Test-Path $dbPath)) {
    Write-Host "Error: No se encuentra la base de datos '$dbPath'" -ForegroundColor Red
    Write-Host "Ejecuta la aplicación primero con: dotnet run" -ForegroundColor Yellow
    exit
}

# Cargar SQLite
Add-Type -Path "C:\Users\astur\.nuget\packages\system.data.sqlite.core\1.0.119\lib\netstandard2.1\System.Data.SQLite.dll"

$connectionString = "Data Source=$dbPath"
$connection = New-Object System.Data.SQLite.SQLiteConnection($connectionString)
$connection.Open()

# Verificar si ya hay admins
$checkCmd = $connection.CreateCommand()
$checkCmd.CommandText = "SELECT COUNT(*) FROM Users WHERE Role = 'Admin'"
$adminCount = [int]$checkCmd.ExecuteScalar()

if ($adminCount -gt 0) {
    Write-Host "Ya existe(n) $adminCount usuario(s) Admin." -ForegroundColor Yellow
    $response = Read-Host "¿Crear otro admin de todas formas? (s/n)"
    if ($response -ne "s") {
        Write-Host "Operación cancelada." -ForegroundColor Yellow
        $connection.Close()
        exit
    }
}

# Solicitar datos
$username = Read-Host "Username (default: admin)"
if ([string]::IsNullOrWhiteSpace($username)) { $username = "admin" }

$email = Read-Host "Email (default: admin@codigoseguro.com)"
if ([string]::IsNullOrWhiteSpace($email)) { $email = "admin@codigoseguro.com" }

$password = Read-Host "Password (default: Admin123!)" -AsSecureString
$passwordText = [Runtime.InteropServices.Marshal]::PtrToStringAuto([Runtime.InteropServices.Marshal]::SecureStringToBSTR($password))
if ([string]::IsNullOrWhiteSpace($passwordText)) { $passwordText = "Admin123!" }

# Validar longitud de password
if ($passwordText.Length -lt 8) {
    Write-Host "`nError: La contraseña debe tener al menos 8 caracteres." -ForegroundColor Red
    $connection.Close()
    exit
}

# Verificar si email existe
$emailCheckCmd = $connection.CreateCommand()
$emailCheckCmd.CommandText = "SELECT COUNT(*) FROM Users WHERE Email = @Email"
$emailParam = $emailCheckCmd.Parameters.Add("@Email", [System.Data.DbType]::String)
$emailParam.Value = $email
$emailExists = [int]$emailCheckCmd.ExecuteScalar() -gt 0

if ($emailExists) {
    Write-Host "`nError: El email '$email' ya está registrado." -ForegroundColor Red
    $connection.Close()
    exit
}

Write-Host "`nGenerando hash BCrypt..." -ForegroundColor Yellow

# Cargar BCrypt
Add-Type -Path "C:\Users\astur\.nuget\packages\bcrypt.net-next\4.0.3\lib\net6.0\BCrypt.Net-Next.dll"
$passwordHash = [BCrypt.Net.BCrypt]::HashPassword($passwordText, 12)

# Insertar usuario
$insertCmd = $connection.CreateCommand()
$insertCmd.CommandText = @"
INSERT INTO Users (Username, Email, PasswordHash, Role, CreatedAt)
VALUES (@Username, @Email, @PasswordHash, 'Admin', @CreatedAt)
"@

$insertCmd.Parameters.AddWithValue("@Username", $username) | Out-Null
$insertCmd.Parameters.AddWithValue("@Email", $email) | Out-Null
$insertCmd.Parameters.AddWithValue("@PasswordHash", $passwordHash) | Out-Null
$insertCmd.Parameters.AddWithValue("@CreatedAt", (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss")) | Out-Null

$insertCmd.ExecuteNonQuery() | Out-Null

Write-Host "`n✅ Usuario Administrador creado exitosamente!" -ForegroundColor Green
Write-Host "`n📋 Credenciales:" -ForegroundColor Cyan
Write-Host "   Username: $username" -ForegroundColor White
Write-Host "   Email: $email" -ForegroundColor White
Write-Host "   Password: $passwordText" -ForegroundColor White
Write-Host "   Role: Admin" -ForegroundColor White
Write-Host "`n🔐 PasswordHash (BCrypt):" -ForegroundColor Cyan
Write-Host "   $($passwordHash.Substring(0, 50))..." -ForegroundColor Gray
Write-Host "`n⚠️  IMPORTANTE: Guarda estas credenciales en un lugar seguro." -ForegroundColor Yellow
Write-Host "`n🌐 Ahora puedes hacer login en: http://localhost:5000/auth.html" -ForegroundColor Green

$connection.Close()
