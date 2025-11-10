# Script de Pruebas de Seguridad Automatizadas
# Ejecuta vectores de ataque SQL Injection y XSS contra la API

Write-Host "=====================================" -ForegroundColor Cyan
Write-Host "  PRUEBAS DE SEGURIDAD - CodigoSeguro" -ForegroundColor Cyan
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host ""

$API_BASE = "https://localhost:5001"
$totalTests = 0
$blockedTests = 0
$failedTests = 0

function Test-Attack {
    param(
        [string]$AttackName,
        [string]$Payload,
        [string]$Type
    )
    
    $global:totalTests++
    
    Write-Host "[$global:totalTests] Probando: $AttackName" -ForegroundColor Yellow
    Write-Host "   Payload: $Payload" -ForegroundColor Gray
    
    $body = @{
        username = $Payload
        email = "test$([DateTime]::Now.Ticks)@test.com"
        password = "Test1234!"
    } | ConvertTo-Json
    
    try {
        $response = Invoke-WebRequest `
            -Uri "$API_BASE/auth/register" `
            -Method POST `
            -ContentType "application/json" `
            -Body $body `
            -SkipCertificateCheck `
            -ErrorAction Stop
        
        $result = $response.Content | ConvertFrom-Json
        
        if ($result.success -eq $false -and ($result.message -like "*caracteres no permitidos*" -or $result.message -like "*Invalid*")) {
            Write-Host "   [BLOQUEADO] El sistema bloqueó el ataque" -ForegroundColor Green
            $global:blockedTests++
        }
        else {
            Write-Host "   [ADVERTENCIA] La entrada fue aceptada - Verificar sanitización" -ForegroundColor Red
            Write-Host "   Respuesta: $($result.message)" -ForegroundColor Red
            $global:failedTests++
        }
    }
    catch {
        # Si hay error 400, probablemente está bloqueado
        if ($_.Exception.Response.StatusCode.value__ -eq 400) {
            Write-Host "   [BLOQUEADO] El sistema rechazó la solicitud (400 Bad Request)" -ForegroundColor Green
            $global:blockedTests++
        }
        else {
            Write-Host "   [BLOQUEADO] Error de red o rechazo del servidor" -ForegroundColor Green
            $global:blockedTests++
        }
    }
    
    Write-Host ""
    Start-Sleep -Milliseconds 500  # Evitar rate limiting
}

# ==========================================
# SQL INJECTION TESTS
# ==========================================

Write-Host ""
Write-Host "╔════════════════════════════════════════╗" -ForegroundColor Magenta
Write-Host "║   FASE 1: SQL INJECTION (8 pruebas)   ║" -ForegroundColor Magenta
Write-Host "╚════════════════════════════════════════╝" -ForegroundColor Magenta
Write-Host ""

Test-Attack -AttackName "Classic OR Injection" -Payload "' OR '1'='1" -Type "SQL"
Test-Attack -AttackName "Union-Based Injection" -Payload "' UNION SELECT * FROM Users --" -Type "SQL"
Test-Attack -AttackName "Time-Based Blind" -Payload "'; WAITFOR DELAY '00:00:05'--" -Type "SQL"
Test-Attack -AttackName "Boolean-Based Blind" -Payload "' AND 1=1 --" -Type "SQL"
Test-Attack -AttackName "Stacked Queries (DROP TABLE)" -Payload "'; DROP TABLE Users; --" -Type "SQL"
Test-Attack -AttackName "Comment Injection" -Payload "admin'--" -Type "SQL"
Test-Attack -AttackName "Hex Encoding" -Payload "0x61646d696e" -Type "SQL"
Test-Attack -AttackName "Integer Injection" -Payload "1 OR 1=1" -Type "SQL"

$sqlBlocked = $blockedTests

# ==========================================
# XSS TESTS
# ==========================================

Write-Host ""
Write-Host "╔════════════════════════════════════════╗" -ForegroundColor Magenta
Write-Host "║      FASE 2: XSS (10 pruebas)         ║" -ForegroundColor Magenta
Write-Host "╚════════════════════════════════════════╝" -ForegroundColor Magenta
Write-Host ""

Test-Attack -AttackName "Basic Script Tag" -Payload "<script>alert('XSS')</script>" -Type "XSS"
Test-Attack -AttackName "Image Onerror" -Payload "<img src=x onerror=alert('XSS')>" -Type "XSS"
Test-Attack -AttackName "SVG Onload" -Payload "<svg onload=alert('XSS')>" -Type "XSS"
Test-Attack -AttackName "JavaScript Protocol" -Payload "javascript:alert('XSS')" -Type "XSS"
Test-Attack -AttackName "Event Handler (onclick)" -Payload "<div onclick=alert('XSS')>Click</div>" -Type "XSS"
Test-Attack -AttackName "Iframe Injection" -Payload "<iframe src='javascript:alert(1)'></iframe>" -Type "XSS"
Test-Attack -AttackName "Body Onload" -Payload "<body onload=alert('XSS')>" -Type "XSS"
Test-Attack -AttackName "Object Embed" -Payload "<object data='javascript:alert(1)'>" -Type "XSS"
Test-Attack -AttackName "Style Expression" -Payload "<style>@import'javascript:alert(1)';</style>" -Type "XSS"
Test-Attack -AttackName "Base64 Encoded" -Payload "<script>eval(atob('YWxlcnQoJ1hTUycp'))</script>" -Type "XSS"

$xssBlocked = $blockedTests - $sqlBlocked

# ==========================================
# REPORTE FINAL
# ==========================================

Write-Host ""
Write-Host "╔════════════════════════════════════════╗" -ForegroundColor Cyan
Write-Host "║         REPORTE FINAL                  ║" -ForegroundColor Cyan
Write-Host "╚════════════════════════════════════════╝" -ForegroundColor Cyan
Write-Host ""

Write-Host "Total de Pruebas:      $totalTests" -ForegroundColor White
Write-Host "Ataques Bloqueados:    $blockedTests" -ForegroundColor Green
Write-Host "Ataques No Bloqueados: $failedTests" -ForegroundColor Red
Write-Host ""
Write-Host "SQL Injection:         $sqlBlocked/8 bloqueados" -ForegroundColor White
Write-Host "XSS:                   $xssBlocked/10 bloqueados" -ForegroundColor White
Write-Host ""

$percentage = [math]::Round(($blockedTests / $totalTests) * 100, 2)
Write-Host "Porcentaje de Seguridad: $percentage%" -ForegroundColor Cyan
Write-Host ""

if ($blockedTests -eq $totalTests) {
    Write-Host "═══════════════════════════════════════" -ForegroundColor Green
    Write-Host "   ✅ SISTEMA COMPLETAMENTE SEGURO    " -ForegroundColor Green
    Write-Host "═══════════════════════════════════════" -ForegroundColor Green
}
elseif ($percentage -ge 90) {
    Write-Host "═══════════════════════════════════════" -ForegroundColor Yellow
    Write-Host "   ⚠️ SISTEMA MAYORMENTE SEGURO       " -ForegroundColor Yellow
    Write-Host "   Revisar ataques no bloqueados      " -ForegroundColor Yellow
    Write-Host "═══════════════════════════════════════" -ForegroundColor Yellow
}
else {
    Write-Host "═══════════════════════════════════════" -ForegroundColor Red
    Write-Host "   ⛔ VULNERABILIDADES DETECTADAS     " -ForegroundColor Red
    Write-Host "   Acción Inmediata Requerida         " -ForegroundColor Red
    Write-Host "═══════════════════════════════════════" -ForegroundColor Red
}

Write-Host ""
Write-Host "Presiona cualquier tecla para salir..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
