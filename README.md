# GeneradorAutoPolizas

Automatización de pólizas contables desde CFDI (XML) e importación de archivos TXT en Contpaqi Contabilidad.

## Requisitos

- Windows 10/11
- .NET 8 SDK
- Contpaqi Contabilidad (con SDK COM)
- Red local (para acceso desde otros equipos)

## Inicio Rápido

```powershell
# 1. Ir al directorio del proyecto
cd C:\Users\David Herrera\proyectos\contabilidad\src\GeneradorAutoPolizas.Web

# 2. Compilar
dotnet build

# 3. Ejecutar
dotnet run
```

O usar el script incluido:

```powershell
.\..\run.ps1        # Compilar y ejecutar
.\..\run.ps1 -Build
.\..\run.ps1 -Clean # Limpiar antes de compilar
.\..\run.ps1 -NoBuild # Solo ejecutar (si ya está compilado)
```

## Acceso

| Equipo | URL |
|--------|-----|
| Local | http://localhost:5000 |
| LAN | http://0.0.0.0:5000 |

## Funcionalidades

1. **Crear póliza desde CFDI** - Seleccionar XML y generar póliza automáticamente
2. **Batch CFDI** - Múltiples XMLs en lote
3. **Importar TXT** - Importar pólizas desde archivos `pólizas*.txt` de Contpaqi
4. **Configurar cuentas** - Mapeo de cuentas por tipo de CFDI

## Estructura

```
src/GeneradorAutoPolizas.Web/
├── Controllers/      # API REST
├── Services/        # SDK COM + lógica de negocio
├── Models/          # Modelos de datos
├── Config/          # Mapeo de cuentas
└── wwwroot/         # Frontend HTML/JS
```

## Tech Stack

- ASP.NET Core 8
- Tailwind CSS + Flowbite (CDN)
- SDK CONTPAQNG (COM Interop)
- System.Xml.Linq (parseo CFDI)
