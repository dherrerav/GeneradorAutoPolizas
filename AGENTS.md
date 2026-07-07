# GeneradorAutoPolizas Web — Automatización de Pólizas Contables desde CFDI + Importación TXT

## Proyecto

Aplicación web ASP.NET Core que permite generar pólizas contables en Contpaqi Contabilidad vía SDK COM (`SDKCONTPAQNG`), con dos orígenes de datos:
1. **CFDI**: Seleccionar archivos XML de CFDI y generar pólizas automáticamente
2. **TXT**: Importar pólizas desde archivos de texto formato Contpaqi (`pólizas*.txt`)

Accesible desde cualquier navegador en la red local.

## Stack Tecnológico

| Componente          | Tecnología                                          |
|---------------------|-----------------------------------------------------|
| Backend             | ASP.NET Core 8 (C#)                                 |
| Frontend            | HTML5 + Tailwind CSS (CDN) + Flowbite (CDN) + vanilla JS |
| SDK Contable        | `SDKCONTPAQNG` (COM Interop) — solo Windows          |
| Parseo XML CFDI     | `System.Xml.Linq` (`XDocument`)                     |
| Runtime             | .NET 8 (Windows host para COM, Linux para dev)      |

> El SDK COM solo funciona en Windows. El servidor debe ejecutarse en una máquina Windows con Contpaqi Contabilidad instalado. El frontend es accesible desde cualquier dispositivo en la LAN.

## ⚠️ Ubicación del Proyecto

El proyecto existe en DOS ubicaciones que deben mantenerse sincronizadas:

| Ubicación | Ruta |
|-----------|------|
| **Windows** (donde corre la app) | `C:\Users\David Herrera\proyectos\contabilidad\` |
| **WSL/Linux** (desarrollo) | `/home/david_herrera/proyectos/contabilidad/` |

Siempre editar los archivos vía `/mnt/c/Users/David Herrera/proyectos/contabilidad/` desde WSL para mantener consistencia.

## Reglas del Loop Engineering

1. **Una tarea a la vez**: Trabaja exactamente UN ítem del plan a la vez. No saltes a la siguiente tarea sin terminar la actual.
2. **Todowrite es tu checklist**: Mantén actualizado `todowrite` después de cada cambio. Refleja fielmente el progreso.
3. **Compila antes de continuar**: Después de escribir o editar cualquier archivo `.cs`, ejecuta `dotnet build` y corrige errores antes de continuar.
4. **Lee antes de escribir**: Antes de modificar un archivo existente, LÉELO completo. No asumas su contenido.
5. **Un archivo a la vez en edición**: No edites más de 2-3 archivos simultáneamente. Prefiere cambios pequeños y precisos.
6. **Pide confirmación en decisiones ambiguas**: Si la spec no cubre un caso, pregunta al usuario antes de decidir.
7. **Commits al final de cada fase**: Solo haz commit cuando el usuario lo solicite explícitamente.
8. **Review automático**: Después de completar una fase (con compilación exitosa), invoca al agente `reviewer` para que inspeccione el código.

## Secuencia de Arranque del Loop

```
1. Lee AGENTS.md completo → entiendes el proyecto, la spec y el plan
2. Revisa `todowrite` para saber dónde te quedaste
3. Lee los archivos existentes en el proyecto para entender el estado actual
4. Identifica la fase actual según el Plan de Implementación
5. Propón el siguiente paso concreto → espera confirmación
6. Ejecuta el paso (escribe código)
7. Compila (`dotnet build`)
8. Si falla → corrige errores → repite paso 7
9. Si compila → corre el revisor
10. Actualiza `todowrite`
11. Repite desde paso 5 hasta completar la fase
12. Al completar fase → pregunta si hacer commit
```

---

## 1. Arquitectura de la Solución

```
┌────────────────────────────────────────────────────────┐
│                     Navegador Web                       │
│  (Flowbite UI — CDN, accesible desde LAN)               │
└────────────────────┬───────────────────────────────────┘
                     │ HTTP (REST JSON + HTML)
                     ▼
┌────────────────────────────────────────────────────────┐
│              ASP.NET Core 8 Web API                     │
│                                                         │
│  wwwroot/      (HTML/JS/CSS con Flowbite CDN)           │
│  Controllers/  (Sesión, CFDI, Pólizas, Importación)     │
│  Services/     (SDK COM + Lectores + Mapeo + Log)       │
│  Models/       (CfdiInfo, PolizaInfo, PolizaArchivo)    │
│  Config/       (MapeoCuentasDefault.json)                │
└────────────────────┬───────────────────────────────────┘
                     │ COM Interop (Windows-only)
                     ▼
┌────────────────────────────────────────────────────────┐
│              Contpaqi Contabilidad                      │
│  (SDKCONTPAQNG — pólizas, cuentas, sesión)              │
│  Solo accesible desde el servidor Windows               │
└────────────────────────────────────────────────────────┘
```

## Estructura de Archivos (real)

```
GeneradorAutoPolizas/
├── GeneradorAutoPolizas.sln
│
├── GeneradorAutoPolizas.Web/               # Proyecto ASP.NET Core 8
│   ├── Program.cs                           # Entry point + DI
│   ├── appsettings.json                     # Config
│   │
│   ├── Controllers/
│   │   ├── SesionController.cs              # API: conexión SDK, empresas
│   │   ├── CfdiController.cs                # API: subir/parsear XML
│   │   ├── PolizaController.cs              # API: crear póliza, batch
│   │   ├── CuentasController.cs             # API: config mapeo + búsqueda cuentas
│   │   ├── ImportacionController.cs         # API: importar pólizas desde TXT
│   │   └── LogsController.cs                # API: consultar logs
│   │
│   ├── Services/
│   │   ├── SDK_Sesion.cs                    # Gestión de sesión SDK COM
│   │   ├── SDK_Poliza.cs                    # Creación de pólizas vía SDK
│   │   ├── SDK_Cuenta.cs                    # Búsqueda de cuentas (STUB)
│   │   ├── LectorCFDI.cs                    # Parseo de XML CFDI
│   │   ├── LectorPolizaArchivo.cs           # Parseo de TXT pólizas
│   │   ├── MapeoCuentas.cs                  # Lógica de asignación de cuentas
│   │   └── LogPolizas.cs                    # Logging a archivo
│   │
│   ├── Models/
│   │   ├── CfdiInfo.cs                      # Datos extraídos del XML
│   │   ├── PolizaInfo.cs                    # Póliza a crear + MovimientoPolizaInfo
│   │   ├── PolizaArchivo.cs                 # Póliza parseada de TXT
│   │   └── MovimientoArchivo.cs             # Movimiento parseado de TXT
│   │
│   ├── Config/
│   │   └── MapeoCuentasDefault.json         # Mapeo default de cuentas
│   │
│   └── wwwroot/
│       ├── index.html                        # Landing / menú principal
│       ├── css/ (vacío — usa CDN)
│       ├── js/
│       │   ├── api.js                        # Cliente HTTP para API
│       │   ├── sesion.js                     # Lógica de conexión
│       │   ├── cfdi.js                       # Lógica CFDI
│       │   ├── resumen.js                    # Lógica de preview/creación
│       │   ├── tipo-poliza.js                # Lógica de tipo de póliza
│       │   ├── cuentas.js                    # Lógica configuración cuentas
│       │   └── importacion.js                # Lógica importación TXT
│       ├── lib/ (vacío — usa CDN)
│       └── pages/
│           ├── sesion.html                   # Conexión / selección empresa
│           ├── seleccion-xml.html            # Subir y seleccionar XMLs
│           ├── tipo-poliza.html              # Confirmar/cambiar tipo
│           ├── resumen.html                  # Vista previa + crear
│           ├── cuentas.html                  # Configurar mapeo de cuentas
│           └── importacion.html              # Importar pólizas desde TXT
│
├── docs/                                     # PDFs documentación SDK
├── examples/                                 # Ejemplos C# del SDK
│
├── opencode.json                             # Config opencode
├── AGENTS.md                                 # Este archivo
└── README.md
```

---

## 2. Flujo de la Aplicación (Web)

### 2.1 Flujo CFDI
```
┌─────────────────────────────┐
│  index.html (Landing)       │
│  Estado: Desconectado       │
│  5 cards de acción          │
└──────────┬──────────────────┘
           │
           ▼
┌─────────────────────────────┐
│  /pages/sesion.html         │
│  - Iniciar conexión SDK     │
│  - Firmar usuario           │
│  - Seleccionar empresa      │
│  - [Abrir Empresa]          │
└──────────┬──────────────────┘
           │
           ▼
┌─────────────────────────────┐
│  index.html (Menú)          │
│  Empresa: ctLAAO610715SP2   │
│                             │
│  [1] Crear una póliza       │
│  [2] Crear varias (batch)   │
│  [3] Importar desde TXT     │  ← opción 3
│  [4] Configurar cuentas     │
│  [5] Cerrar sesión          │
└──────┬──────────┬───────────┘
       │          │
       ▼          ▼
  Una póliza    Batch
       │          │
       ▼          ▼
  seleccion-   seleccion-
  xml.html     xml.html
  (single)     (multiple)
       │          │
       ▼          ▼
  tipo-poliza  tipo-poliza
  .html        .html (auto)
       │          │
       ▼          ▼
  resumen.html  resumen.html
  (preview)     (tabla checks)
       │          │
       ▼          ▼
  POST /api/    POST /api/
  poliza/crear  poliza/batch
```

### 2.2 Flujo Importación TXT

```
┌─────────────────────────────┐
│  index.html → card #3       │
│  "Importar desde TXT"       │
└──────────┬──────────────────┘
           ▼
┌─────────────────────────────┐
│  /pages/importacion.html    │
│  Paso 1: Seleccionar        │
│  empresa origen (directorio)│
│  y archivo pólizas*.txt     │
└──────────┬──────────────────┘
           ▼
┌─────────────────────────────┐
│  Paso 2: Preview            │
│  Tabla con checkboxes       │
│  (pólizas del archivo)      │
│  Permite seleccionar        │
│  cuáles importar            │
└──────────┬──────────────────┘
           ▼
┌─────────────────────────────┐
│  Paso 3: Importar           │
│  Progreso con resultados    │
│  (importadas/errores)       │
└─────────────────────────────┘
```

---

## 3. Modelos de Datos

### CfdiInfo (CFDI parseado)
```csharp
public class CfdiInfo { /* UUID, Version, Serie, Folio, Fecha,
   TipoDeComprobante, FormaPago, MetodoPago, UsoCfdi,
   RfcEmisor, NombreEmisor, RfcReceptor, NombreReceptor,
   SubTotal, Total, Moneda, TipoCambio, Descuento,
   TotalImpuestosTrasladados, TotalImpuestosRetenidos,
   Traslados, Retenciones, ComplementosPago, Nomina,
   XmlRawPath */ }
```

### PolizaInfo / MovimientoPolizaInfo (póliza a crear en SDK)
```csharp
public class PolizaInfo {
    public int Tipo { get; set; }            // 1=Ingresos, 2=Egresos, 3=Diario
    public DateTime Fecha { get; set; }
    public string Concepto { get; set; }
    public int Clase { get; set; }           // 1 = afectar
    public int Impresa { get; set; }         // 0 = digital
    public List<MovimientoPolizaInfo> Movimientos { get; set; }
}

public class MovimientoPolizaInfo {
    public int NumMovto { get; set; }
    public string CodigoCuenta { get; set; }
    public int TipoMovto { get; set; }       // 1=Cargo, 2=Abono
    public decimal Importe { get; set; }
    public decimal ImporteME { get; set; }
    public string Referencia { get; set; }
}
```

### PolizaArchivo / MovimientoArchivo (póliza parseada de TXT)
```csharp
public class PolizaArchivo {
    public DateTime Fecha { get; set; }
    public int TipoPoliza { get; set; }      // 1=Ingresos, 2=Egresos, 3=Diario
    public int Folio { get; set; }
    public int Clase { get; set; }
    public int Impresa { get; set; }
    public string Concepto { get; set; }
    public string UUID { get; set; }
    public int Diario { get; set; }
    public List<MovimientoArchivo> Movimientos { get; set; }
}

public class MovimientoArchivo {
    public string Cuenta { get; set; }
    public string Referencia { get; set; }
    public int Tipo { get; set; }             // 0=Cargo, 1=Abono
    public decimal Importe { get; set; }
}
```

---

## 4. API REST Endpoints (reales)

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/sesion/status` | Estado de conexión SDK |
| POST | `/api/sesion/conectar` | Iniciar conexión SDK |
| POST | `/api/sesion/firmar` | Firmar usuario Contpaqi |
| GET | `/api/sesion/empresas` | Listar empresas disponibles |
| POST | `/api/sesion/abrir` | Abrir empresa |
| POST | `/api/sesion/cerrar` | Cerrar empresa y conexión |
| POST | `/api/cfdi/parsear` | Subir XML y parsear → CfdiInfo |
| POST | `/api/cfdi/parsear-multiple` | Subir múltiples XMLs |
| GET | `/api/poliza/preview` | Generar movimientos (preview) |
| POST | `/api/poliza/crear` | Crear una póliza |
| POST | `/api/poliza/batch` | Crear múltiples pólizas |
| GET | `/api/cuentas/mapeo` | Obtener mapeo actual |
| PUT | `/api/cuentas/mapeo` | Actualizar mapeo de cuentas |
| GET | `/api/cuentas/buscar?q=` | Buscar cuentas en Contpaqi |
| GET | `/api/importacion/archivos` | Listar archivos pólizas*.txt en directorio |
| GET | `/api/importacion/preview` | Preview de pólizas en archivo TXT |
| POST | `/api/importacion/importar` | Importar pólizas seleccionadas |
| GET | `/api/logs` | Consultar logs de pólizas creadas |

---

## 5. Lógica de Mapeo CFDI → Movimientos

### PAGO (tipo "P")
| Mov | Tipo | Cuenta | Importe |
|-----|------|--------|---------|
| 1 | CARGO | BANCOS | Total |
| 2 | ABONO | CLIENTES | Total |
| + | IVA | IVAPorPagar/IVAAcreditable | Impuestos |

### INGRESO (tipo "I")
| Mov | Tipo | Cuenta | Importe |
|-----|------|--------|---------|
| 1 | CARGO | BANCOS/CAJA | Total |
| 2 | ABONO | INGRESOS | SubTotal |
| 3 | ABONO | IVA x Cobrar | TotalImpuestosTrasladados |

### EGRESO (tipo "E")
| Mov | Tipo | Cuenta | Importe |
|-----|------|--------|---------|
| 1 | CARGO | GASTOS/COMPRAS | SubTotal |
| 2 | CARGO | IVA Acreditable | TotalImpuestosTrasladados |
| 3 | ABONO | BANCOS/PROVEEDORES | Total |

---

## 6. Formato TXT de Pólizas (Contpaqi)

Formato de ancho fijo (fixed-width), codificación UTF-8.

### Header (línea que empieza con `P`)
| Posición | Campo | Longitud |
|----------|-------|----------|
| 0 | `P` fijo | 1 |
| 1-8 | Fecha (yyyymmdd) | 8 |
| 9-14 | Espacios | 6 |
| 15 | Tipo póliza (1=ING, 2=EGR, 3=DIA) | 1 |
| 16-23 | Espacios | 8 |
| 24-25 | Folio | 2 |
| 26 | Espacio | 1 |
| 27 | Clase | 1 |
| 28 | Espacio | 1 |
| 29 | Impresa | 1 |
| 30-39 | Espacios | 10 |
| 40-140 | Concepto | 101 |
| 141-142 | Diario | 2 |
| 143-147 | Espacios | 5 |
| 148-183 | UUID | 36 |

Total header: 186 caracteres.

### Movimiento (línea que empieza con `M1`)
| Posición | Campo | Longitud |
|----------|-------|----------|
| 0-2 | `M1 ` fijo | 3 |
| 3-10 | Código de cuenta | 8 |
| 11-58 | Referencia | 48 |
| 59-63 | Espacios | 5 |
| 64 | Tipo (0=Cargo, 1=Abono) | 1 |
| 65 | Espacio | 1 |
| 66-81 | Importe (14 enteros + 2 decimales, sin punto) | 16 |
| 82+ | Resto (posiciones adicionales no usadas) | 191 |

Total movimiento: 273 caracteres.

> Nota: En archivos antiguos (2011) todos los movimientos usan `M1` como prefijo fijo. El número de movimiento se asigna por orden de aparición en el archivo.

---

## 7. Pantallas (Flowbite UI via CDN)

### 7.1 Landing / Menú Principal (index.html)

```
┌──────────────────────────────────────────────────────────┐
│  🏢 GeneradorAutoPolizas      [● Conectado] [Cerrar]    │
│  Empresa: ctLAAO610715SP2                                │
│                                                           │
│  ┌──────────────────────────────────────────────────────┐│
│  │  1. Conectar con Contpaqi                           ││
│  └──────────────────────────────────────────────────────┘│
│                                                           │
│  ┌──────────────────────────────────────────────────────┐│
│  │  2. 📄 Crear una póliza desde CFDI                  ││
│  └──────────────────────────────────────────────────────┘│
│                                                           │
│  ┌──────────────────────────────────────────────────────┐│
│  │  3. 📚 Crear varias pólizas (batch)                 ││
│  └──────────────────────────────────────────────────────┘│
│                                                           │
│  ┌──────────────────────────────────────────────────────┐│
│  │  4. 📥 Importar pólizas desde archivo TXT           ││
│  └──────────────────────────────────────────────────────┘│
│                                                           │
│  ┌──────────────────────────────────────────────────────┐│
│  │  5. ⚙️  Configurar mapeo de cuentas                 ││
│  └──────────────────────────────────────────────────────┘│
└──────────────────────────────────────────────────────────┘
```

### 7.2 Importación TXT (importacion.html)
```
┌──────────────────────────────────────────────────────────┐
│  Importar pólizas desde archivo TXT                       │
│                                                           │
│  [Paso 1/3] Seleccionar archivo                           │
│  Empresa origen: [ctIng_Octavio_Enrique... ▼]            │
│  Archivo:        [pólizas 2011.txt         ▼]            │
│  [Siguiente →]                                            │
│                                                           │
│  ────────────────────────────────────────────              │
│  [Paso 2/3] Vista previa                                  │
│  ☑ # │ Fecha     │ Tipo      │ Folio │ Total            │
│  ☑ 1 │ 2011-01-03│ EGRESOS   │ 1     │ $2,500.00        │
│  ☑ 2 │ 2011-01-07│ INGRESOS  │ 5     │ $63,967.99       │
│  [← Atrás]  [Importar 2 pólizas →]                       │
│                                                           │
│  ────────────────────────────────────────────              │
│  [Paso 3/3] Resultados                                    │
│  Progreso: [████████░░░░] 2/3                             │
│  ✅ Póliza 1: Importada correctamente (folio 1)          │
│  ✅ Póliza 5: Importada correctamente (folio 5)          │
└──────────────────────────────────────────────────────────┘
```

---

## 8. Problemas Conocidos / Pendientes

| # | Problema | Severidad | Estado |
|---|----------|-----------|--------|
| 1 | `SDK_Cuenta.Buscar()` usa file-based catalog en vez de SDK COM | Media | Resuelto (workaround) |
| 2 | Al importar TXT, SDK agrega `_CU-ADRE0` en pólizas INGRESO/EGRESO | Alta | Resuelto (forzar tipo DIARIO 3) |
| 3 | Cuadre de póliza: `poliza.Cuadre` es read-only, no se puede deshabilitar por SDK | Media | Pendiente |
| 4 | Proyecto divergido entre WSL y Windows | Alta | Pendiente |
| 5 | Preview no tiene paginación para archivos grandes (>500 pólizas) | Baja | Pendiente |
| 6 | No se filtra por ejercicio — falla si el año no existe en empresa destino | Media | Pendiente |
| 7 | `firmaUsuario()` abre diálogo modal en escritorio Windows — bloquea HTTP request | Alta | Resuelto (fire-and-forget + botón "Verificar Estado") |

---

## 9. Plan de Implementación Actualizado

### ✅ Fase 1 — Proyecto Web Base (COMPLETADA)
1. Crear proyecto ASP.NET Core 8 con dotnet CLI
2. Configurar Tailwind CSS + Flowbite (via CDN)
3. Estructura de wwwroot/ (HTML, CSS, JS)
4. `SDK_Sesion.cs` — conexión SDK, login, abrir empresa
5. Endpoints de sesión (`/api/sesion/*`)
6. Página de conexión (sesion.html)
7. Menú principal (index.html)

### ✅ Fase 2 — Lectura de CFDI (COMPLETADA)
8. `CfdiInfo.cs` + `LectorCFDI.cs` — parseo de XML
9. Endpoint `/api/cfdi/parsear`
10. Página seleccion-xml.html con drag & drop
11. Lógica de decisión automática de tipo de póliza

### ✅ Fase 3 — Creación de Pólizas (COMPLETADA)
12. `PolizaInfo.cs`, `MovimientoPolizaInfo.cs`
13. `SDK_Poliza.cs` — creación de pólizas vía SDK
14. `SDK_Cuenta.cs` — búsqueda de cuentas (STUB — pendiente)
15. `MapeoCuentas.cs` + `MapeoCuentasDefault.json`
16. Página tipo-poliza.html
17. Página resumen.html + endpoint preview/crear
18. Flujo completo: subir XML → póliza creada

### ✅ Fase 4 — Batch y Extras (COMPLETADA)
19. Endpoint `/api/poliza/batch`
20. Logging de pólizas creadas (archivo + endpoint)
21. Página de configuración de mapeo de cuentas
22. Persistencia de configuración por empresa
23. Manejo robusto de errores

### ✅ Fase 5 — Importación TXT (COMPLETADA)
24. `LectorPolizaArchivo.cs` — parser de formato TXT
25. `PolizaArchivo.cs` + `MovimientoArchivo.cs` — modelos
26. `ImportacionController.cs` — endpoints archivos/preview/importar
27. Página importacion.html con wizard 3 pasos
28. `importacion.js` — lógica de UI

### ✅ Fase 6 — Correcciones y Pendientes (COMPLETADA)
29. Implementar `SDK_Cuenta.Buscar()` — file-based catalog, Latin-1, thread-safe cache
30. Resolver cuadre `_CU-ADRE0` — forzar tipo DIARIO (3) en TXT import
31. Sincronizar WSL ↔ Windows

### ✅ Fase 7 — SDK Restart Recovery & Batch Feb 2026 (COMPLETADA)
32. Diagnóstico: SDK COM server caído requería matar procesos SDK y re-registrar
33. `conexionActiva` en 0 tras restart → `iniciaConexion()` retorna null/void → quitado `int result` cast
34. `abreEmpresa()` fallaba con java.lang.NullPointerException → `firmaUsuario()` requería diálogo en escritorio
35. `firmaUsuario()` ahora fire-and-forget con botón "Verificar Estado" en UI
36. **46/46 pólizas CFDI Feb 2026 creadas exitosamente** (folios 25174-25219)

---

## 10. Dependencias

| Dependencia | Propósito | Instalación |
|-------------|-----------|-------------|
| ASP.NET Core 8 | Backend web | dotnet new webapi |
| Tailwind CSS | Estilos utility-first | CDN (`cdn.tailwindcss.com`) |
| Flowbite | Componentes UI | CDN (`cdn.jsdelivr.net/npm/flowbite`) |
| SDKCONTPAQNG | SDK Contpaqi COM | Solo en Windows (COM) |
| System.Xml.Linq | Parseo CFDI | Incluido en .NET |

---

## 11. Logging

Todas las pólizas creadas se registran en `%APPDATA%\GeneradorAutoPolizas\log_polizas.txt` con:
- Fecha/hora, empresa, UUID, tipo de póliza, folio, importe total
- Endpoint adicional: `GET /api/logs` para consultar desde UI

---

## 12. Consideraciones Técnicas

- **COM + Web**: El SDK COM requiere una sesión de Windows. El servidor ASP.NET Core debe ejecutarse en Windows y mantener la sesión como singleton.
- **Subida de archivos**: Los XML se suben al servidor, se guardan temporalmente en `wwwroot/uploads/`, se parsean y se eliminan después de crear la póliza.
- **Seguridad en LAN**: Sin autenticación (red local confiable). Si se requiere en el futuro, agregar JWT simple.
- **Responsive**: Flowbite es responsive por defecto. Funciona en tablets y móviles de la LAN.
- **SDK ProgID**: Usar `SDKCONTPAQNG.TSdk*` (sin `Lib`). Ej: `SDKCONTPAQNG.TSdkPoliza`, `SDKCONTPAQNG.TSdkCuenta`.
- **Dos ubicaciones**: El proyecto existe en WSL y Windows. Editar siempre vía `/mnt/c/`. Sincronizar con `cp` después de ediciones.
- **Compilar**: Usar `dotnet build` desde Windows PowerShell: `$env:PATH = 'C:\Program Files\dotnet;' + $env:PATH; dotnet build 'C:\Users\David Herrera\proyectos\contabilidad\src\GeneradorAutoPolizas.Web'`
- **App URL**: `http://0.0.0.0:5000` (LAN; desde WSL usar `172.26.224.1:5000`).
- **`firmaUsuario()` bloqueante**: Abre un diálogo modal de inicio de sesión en el escritorio de Windows. No debe llamarse desde el hilo HTTP porque bloquea. Implementado como fire-and-forget con botón "Verificar Estado" en UI. El usuario solo necesita firmar una vez por sesión de Contpaqi.
- **Flujo correcto de sesión SDK**: `conexionActiva==0 ⇒ iniciaConexion()` → `conexionActiva==1 && usuarioIngresado==0 ⇒ firmaUsuario()` → `conexionActiva==1 && usuarioIngresado==1 ⇒ abreEmpresa()`. `abreEmpresa()` falla si `ingresoUsuario==0`.
- **Reinicio completo tras caída SDK**: Si SDK deja de responder (`RPC_S_SERVER_UNAVAILABLE`), matar `SDKCONTPAQNG.exe` y `CONTPAQ_I_SERVIDOR*`, ejecutar `SDKCONTPAQNG.exe /regserver`, reiniciar dotnet.