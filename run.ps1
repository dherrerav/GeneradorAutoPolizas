# GeneradorAutoPolizas - Script de Ejecución
# Ubicación: C:\Users\David Herrera\proyectos\contabilidad\run.ps1

param(
    [switch]$Build,
    [switch]$NoBuild,
    [switch]$Clean
)

$ErrorActionPreference = "Stop"
$ProjectDir = "C:\Users\David Herrera\proyectos\contabilidad\src\GeneradorAutoPolizas.Web"
$ProjectFile = "$ProjectDir\GeneradorAutoPolizas.Web.csproj"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host " GeneradorAutoPolizas - Script de Ejecución" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Cambio al directorio del proyecto
Set-Location $ProjectDir

# Clean
if ($Clean) {
    Write-Host "[1/3] Limpiando compilación anterior..." -ForegroundColor Yellow
    dotnet clean -c Debug
    Remove-Item -Recurse -Force "$ProjectDir\bin" -ErrorAction SilentlyContinue
    Remove-Item -Recurse -Force "$ProjectDir\obj" -ErrorAction SilentlyContinue
    Write-Host "Limpieza completada." -ForegroundColor Green
    Write-Host ""
}

# Build
if ($Clean -or $Build -or -not $NoBuild) {
    Write-Host "[1/3] Compilando proyecto..." -ForegroundColor Yellow
    $result = dotnet build -c Debug
    if ($LASTEXITCODE -ne 0) {
        Write-Host "ERROR: La compilación falló." -ForegroundColor Red
        exit 1
    }
    Write-Host "Compilación exitosa." -ForegroundColor Green
    Write-Host ""
}

# Run
Write-Host "[2/3] Iniciando servidor..." -ForegroundColor Yellow
Write-Host "URL: http://localhost:5000" -ForegroundColor Cyan
Write-Host "LAN: http://0.0.0.0:5000" -ForegroundColor Cyan
Write-Host ""
Write-Host "Presiona Ctrl+C para detener el servidor" -ForegroundColor Gray
Write-Host ""

dotnet run --no-build -c Debug
