---
name: sdk-contpaqi
description: Use cuando trabajes con el SDK COM de Contpaqi Contabilidad (SDKCONTPAQNGLib). Cubre sesión, empresas, pólizas, movimientos, cuentas contables y manejo de errores del SDK. Usa los ejemplos reales en examples/ como referencia.
---

# SDK Contpaqi Contabilidad (SDKCONTPAQNGLib)

## Referencia COM

- GUID: `{4A6A81F3-B2B3-448C-A557-A005091BE801}`
- En .csproj: `<COMReference Include="SDKCONTPAQNGLib">`
- Se registra automáticamente al instalar Contpaqi Contabilidad
- WrapperTool: `tlbimp`, EmbedInteropTypes: `True`

## Ciclo de vida de sesión (patrón de examples/)

```csharp
TSdkSesion lSdkSesion = new TSdkSesion();

// 1. Iniciar conexión
if (lSdkSesion.conexionActiva == 0)
    lSdkSesion.iniciaConexion();

// 2. Firmar usuario (abre diálogo Contpaqi)
if (lSdkSesion.conexionActiva == 1 && lSdkSesion.ingresoUsuario == 0)
    lSdkSesion.firmaUsuario();

// 3. Abrir empresa
int result = lSdkSesion.abreEmpresa("ctLa_Casa_Azul_SA_de_CV");
if (result == 0)
    // error: lSdkSesion.UltimoMsjError

// 4. Cerrar
lSdkSesion.cierraEmpresa();
lSdkSesion.finalizaConexion();
```

## Estados

- `lSdkSesion.conexionActiva`: 1 = conectado, 0 = desconectado
- `lSdkSesion.ingresoUsuario`: 1 = usuario firmado, 0 = sin usuario
- `lSdkSesion.UltimoMsjError`: string con el último error
- SDK retorna 0 en error, >0 en éxito

## Creación de pólizas (patrón de PolizaC.cs)

```csharp
TSdkPoliza lSdkPoliza = new TSdkPoliza();
lSdkPoliza.setSesion(lSdkSesion);
lSdkPoliza.iniciarInfo();

lSdkPoliza.Tipo = ETIPOPOLIZA.TIPO_EGRESOS;   // 1=Ingresos, 2=Egresos, 3=Diario
lSdkPoliza.Clase = ECLASEPOLIZA.CLASE_AFECTAR; // 1
lSdkPoliza.Impresa = 0;   // digital
lSdkPoliza.Fecha = DateTime.Today;
lSdkPoliza.SistOrigen = ESISTORIGEN.ORIG_CONTPAQNG; // 1
lSdkPoliza.Ajuste = 0;
lSdkPoliza.Concepto = "CFDI UUID: XXXX";

// Cada movimiento requiere iniciarInfo() ANTES de llenar propiedades
TSdkMovimientoPoliza lSdkMovto = new TSdkMovimientoPoliza();
lSdkMovto.setSesion(lSdkSesion);

// --- CARGO ---
lSdkMovto.iniciarInfo();  // <-- IMPORTANTE: reinicia el objeto
lSdkMovto.NumMovto = 1;
lSdkMovto.CodigoCuenta = "5010800";
lSdkMovto.TipoMovto = ETIPOIMPORTEMOVPOLIZA.MOVPOLIZA_CARGO; // 1
lSdkMovto.Importe = 100m;
lSdkMovto.ImporteME = 0m;
lSdkMovto.Diario = 0;
lSdkMovto.SegmentoNegocio = "0";
int r = lSdkPoliza.agregaMovimiento(lSdkMovto); // >0 = éxito

// --- ABONO ---
lSdkMovto.iniciarInfo();  // reinicia para el 2do movimiento
lSdkMovto.NumMovto = 2;
lSdkMovto.CodigoCuenta = "1020001";
lSdkMovto.TipoMovto = ETIPOIMPORTEMOVPOLIZA.MOVPOLIZA_ABONO; // 2
lSdkMovto.Importe = 100m;
lSdkMovto.ImporteME = 0m;
lSdkMovto.Diario = 0;
lSdkMovto.SegmentoNegocio = "0";
r = lSdkPoliza.agregaMovimiento(lSdkMovto);

// --- CREAR PÓLIZA ---
int idPoliza = lSdkPoliza.crea();  // 0 = error, >0 = ID asignado
if (idPoliza == 0)
    string error = lSdkPoliza.getMensajeError();
```

## Tipos SDK

| Constante | Valor | Descripción |
|-----------|-------|-------------|
| `TIPO_INGRESOS` | 1 | Póliza de Ingresos |
| `TIPO_EGRESOS` | 2 | Póliza de Egresos |
| `TIPO_DIARIO` | 3 | Póliza de Diario |
| `CLASE_AFECTAR` | 1 | Afectar saldos |
| `MOVPOLIZA_CARGO` | 1 | Cargo (débito) |
| `MOVPOLIZA_ABONO` | 2 | Abono (crédito) |
| `ORIG_CONTPAQNG` | 1 | Sistema origen Contpaqi |

## TSdkEgreso (egreso bancario asociado a póliza)

```csharp
TSdkEgreso lSdkEgreso = new TSdkEgreso();
lSdkEgreso.setSesion(lSdkSesion);
lSdkEgreso.iniciarInfo();

lSdkEgreso.TipoDocumento = "45"; // Egreso bancario
lSdkEgreso.Fecha = DateTime.Today;
lSdkEgreso.Ejercicio = 2015;
lSdkEgreso.Periodo = 6;
lSdkEgreso.FechaAplicacion = DateTime.Today;
lSdkEgreso.CodigoPersona = "2";
lSdkEgreso.BeneficiarioPagador = "Nombre";
lSdkEgreso.IdCuentaCheques = 1;
lSdkEgreso.Total = montoTotal;
lSdkEgreso.Referencia = "Contabilidad";
lSdkEgreso.Concepto = "Póliza desde SDK";
lSdkEgreso.CuentaDestino = "12345678";
lSdkEgreso.MetodoDePago = "03"; // Transferencia
lSdkEgreso.BancoDestino = 14;
lSdkEgreso.EjercicioPol = ejercicio;
lSdkEgreso.PeriodoPol = periodo;
lSdkEgreso.TipoPol = 2; // Egresos
lSdkEgreso.NumPol = numeroPoliza;
lSdkEgreso.IdPoliza = idPoliza;
lSdkEgreso.Origen = 11; // CONTPAQi Contabilidad

int r = lSdkEgreso.crea();  // >0 = éxito
```

## Obtener número de póliza

```csharp
TSdkPoliza pol = new TSdkPoliza();
pol.setSesion(lSdkSesion);
pol.iniciarInfo();
int ultimoNum = pol.getUltimoNumero(ejercicio, periodo, ETIPOPOLIZA.TIPO_EGRESOS);
// El último creado es ultimoNum - 1
```

## Manejo de errores

- Siempre verificar retorno: 0 = error, != 0 = éxito
- Usar `poliza.getMensajeError()` o `lSdkSesion.UltimoMsjError`
- Error común: cuenta no existe → validar antes de crear
- Abrir empresa falla si el nombre no coincide exactamente con BD
