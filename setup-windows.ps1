# GeneradorAutoPolizas — Setup para Windows
# Ejecutar en PowerShell como Administrador

Write-Host "=== GeneradorAutoPolizas - Setup Windows ===" -ForegroundColor Cyan

# 1. Verificar .NET SDK 8
try {
    $version = dotnet --version
    Write-Host "[OK] .NET SDK $version detectado" -ForegroundColor Green
} catch {
    Write-Host "[!] .NET SDK no encontrado. Descargar e instalar desde:" -ForegroundColor Yellow
    Write-Host "    https://dotnet.microsoft.com/download/dotnet/8.0" -ForegroundColor Yellow
    exit 1
}

# 2. Verificar Contpaqi (COM SDK)
try {
    $comObj = New-Object -ComObject SDKCONTPAQNGLib.TSdkSesion -ErrorAction Stop
    Write-Host "[OK] SDK CONTPAQi (COM) detectado" -ForegroundColor Green
    [System.Runtime.InteropServices.Marshal]::ReleaseComObject($comObj) | Out-Null
} catch {
    Write-Host "[!] SDK CONTPAQi no detectado. Asegúrate que Contpaqi Contabilidad esté instalado." -ForegroundColor Yellow
    Write-Host "    Continuando igualmente (modo desconectado)..." -ForegroundColor Yellow
}

# 3. Construir proyecto
Write-Host "[...] Restaurando paquetes y compilando..." -ForegroundColor Cyan
Set-Location src\GeneradorAutoPolizas.Web
dotnet restore
dotnet build
if ($LASTEXITCODE -ne 0) {
    Write-Host "[ERROR] Compilación fallida" -ForegroundColor Red
    exit 1
}
Write-Host "[OK] Compilación exitosa" -ForegroundColor Green

# 4. Ejecutar
Write-Host ""
Write-Host "=== APLICACIÓN LISTA ===" -ForegroundColor Green
Write-Host "Ejecutar con:" -ForegroundColor Cyan
Write-Host "  cd src\GeneradorAutoPolizas.Web" -ForegroundColor White
Write-Host "  dotnet run" -ForegroundColor White
Write-Host ""
Write-Host "Abrir en navegador: http://localhost:5000" -ForegroundColor Cyan
Write-Host "Desde otro PC en la LAN: http://<IP-DEL-SERVIDOR>:5000" -ForegroundColor Cyan
