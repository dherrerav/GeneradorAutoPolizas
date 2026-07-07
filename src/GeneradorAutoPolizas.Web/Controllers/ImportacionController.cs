using GeneradorAutoPolizas.Web.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/importacion")]
public class ImportacionController : ControllerBase
{
    private readonly SDK_Poliza _poliza;
    private readonly SDK_Sesion _sesion;
    private readonly LogPolizas _log;
    private readonly LectorPolizaArchivo _lector;

    public ImportacionController(SDK_Poliza poliza, SDK_Sesion sesion, LogPolizas log, LectorPolizaArchivo lector)
    {
        _poliza = poliza;
        _sesion = sesion;
        _log = log;
        _lector = lector;
    }

    [HttpGet("archivos")]
    public IActionResult ListarArchivos([FromQuery] string directorio = "")
    {
        try
        {
            if (string.IsNullOrWhiteSpace(directorio))
                directorio = BaseDir;

            if (!Directory.Exists(directorio) || !directorio.StartsWith(BaseDir, StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { error = $"El directorio no existe: {directorio}" });

            var archivos = Directory.GetFiles(directorio, "pólizas*.txt")
                .Select(f => new
                {
                    nombre = Path.GetFileName(f),
                    ruta = f,
                    tamano = new FileInfo(f).Length
                })
                .OrderBy(a => a.nombre)
                .ToList();

            return Ok(new { directorio, archivos });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    private const string BaseDir = @"C:\Compac\Empresas";

    private static string SanitizarRuta(string ruta)
    {
        if (ruta.Contains(".."))
            throw new Exception("Ruta inválida: no se permiten rutas relativas");
        var full = Path.IsPathRooted(ruta) ? ruta : Path.Combine(BaseDir, ruta);
        full = Path.GetFullPath(full);
        if (!full.StartsWith(BaseDir, StringComparison.OrdinalIgnoreCase))
            throw new Exception("Ruta fuera del directorio permitido");
        return full;
    }

    [HttpGet("preview")]
    public IActionResult Preview([FromQuery] string ruta)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(ruta))
                return BadRequest(new { error = "Archivo no encontrado" });
            var rutaSegura = SanitizarRuta(ruta);
            if (!System.IO.File.Exists(rutaSegura))
                return BadRequest(new { error = "Archivo no encontrado" });

            var polizas = _lector.LeerArchivo(rutaSegura);

            var resultado = polizas.Select((p, i) => new
            {
                indice = i,
                fecha = p.Fecha.ToString("yyyy-MM-dd"),
                tipoPoliza = p.TipoPoliza,
                tipoTexto = p.TipoPoliza switch { 1 => "INGRESOS", 2 => "EGRESOS", 3 => "DIARIO", _ => "DESCONOCIDO" },
                folio = p.Folio,
                concepto = p.Concepto,
                uuid = p.UUID,
                movimientos = p.Movimientos.Select(m => new
                {
                    cuenta = m.Cuenta,
                    referencia = m.Referencia,
                    tipo = m.Tipo,
                    tipoTexto = m.Tipo == 0 ? "CARGO" : "ABONO",
                    importe = m.Importe
                }).ToList(),
                totalCargos = p.Movimientos.Where(m => m.Tipo == 0).Sum(m => m.Importe),
                totalAbonos = p.Movimientos.Where(m => m.Tipo == 1).Sum(m => m.Importe)
            }).ToList();

            return Ok(new
            {
                archivo = Path.GetFileName(ruta),
                totalPolizas = polizas.Count,
                polizas = resultado
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("importar")]
    public IActionResult Importar([FromBody] ImportarRequest request)
    {
        if (!_sesion.ConexionActiva || string.IsNullOrEmpty(_sesion.EmpresaAbierta))
            return BadRequest(new { error = "No hay una empresa abierta en Contpaqi. Abra una empresa destino primero." });

        try
        {
            var rutaSegura = SanitizarRuta(request.Ruta);
            if (!System.IO.File.Exists(rutaSegura))
                return BadRequest(new { error = "Archivo no encontrado" });
            var polizas = _lector.LeerArchivo(rutaSegura);
            var seleccionadas = request.Indices?.Any() == true
                ? polizas.Where((_, i) => request.Indices.Contains(i)).ToList()
                : polizas;

            var resultados = new List<ImportacionResult>();

            foreach (var pol in seleccionadas)
            {
                try
                {
                    var (id, folio) = _poliza.CrearPolizaDesdeArchivo(pol);

                    _log.Registrar(
                        empresa: _sesion.EmpresaAbierta,
                        uuid: pol.UUID ?? "S/U",
                        tipoPoliza: 3,
                        folio: folio,
                        total: pol.Movimientos.Sum(m => m.Importe),
                        exitoso: true);

                    resultados.Add(new ImportacionResult
                    {
                        Exitoso = true,
                        Folio = folio,
                        Concepto = pol.Concepto,
                        Mensaje = $"Importada correctamente (folio {folio})"
                    });
                }
                catch (Exception ex)
                {
                    resultados.Add(new ImportacionResult
                    {
                        Exitoso = false,
                        Folio = pol.Folio,
                        Concepto = pol.Concepto,
                        Mensaje = ex.Message
                    });
                }
            }

            return Ok(new
            {
                total = seleccionadas.Count,
                importadas = resultados.Count(r => r.Exitoso),
                errores = resultados.Count(r => !r.Exitoso),
                resultados
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}

public class ImportarRequest
{
    public string Ruta { get; set; } = "";
    public List<int>? Indices { get; set; }
}

public class ImportacionResult
{
    public bool Exitoso { get; set; }
    public int Folio { get; set; }
    public string Concepto { get; set; } = "";
    public string Mensaje { get; set; } = "";
}
