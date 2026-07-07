using GeneradorAutoPolizas.Web.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/cfdi")]
public class CfdiController : ControllerBase
{
    private readonly IWebHostEnvironment _env;

    public CfdiController(IWebHostEnvironment env)
    {
        _env = env;
    }

    [HttpPost("parsear")]
    public async Task<IActionResult> Parsear(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { error = "Archivo no válido o vacío" });

        if (!file.FileName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { error = "Solo se aceptan archivos XML" });

        try
        {
            var uploadsDir = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsDir);

            var fileName = $"{Guid.NewGuid():N}_{file.FileName}";
            var path = Path.Combine(uploadsDir, fileName);

            await using (var stream = new FileStream(path, FileMode.Create))
                await file.CopyToAsync(stream);

            var cfdi = LectorCFDI.Leer(path);
            return Ok(cfdi);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = $"Error al parsear CFDI: {ex.Message}" });
        }
    }

    [HttpPost("parsear-ruta")]
    public IActionResult ParsearRuta([FromBody] ParsearRutaRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Ruta) || !System.IO.File.Exists(request.Ruta))
            return BadRequest(new { error = "Archivo no encontrado" });

        try
        {
            var cfdi = LectorCFDI.Leer(request.Ruta);
            return Ok(cfdi);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = $"Error al parsear CFDI: {ex.Message}" });
        }
    }

    [HttpPost("procesar-carpeta")]
    public IActionResult ProcesarCarpeta([FromBody] ProcesarCarpetaRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Directorio) || !Directory.Exists(request.Directorio))
            return BadRequest(new { error = "Directorio no encontrado" });

        var exitosos = new List<object>();
        var errores = new List<object>();
        foreach (var archivo in Directory.GetFiles(request.Directorio, "*.xml"))
        {
            try
            {
                var cfdi = LectorCFDI.Leer(archivo);
                exitosos.Add(new { archivo = Path.GetFileName(archivo), uuid = cfdi.UUID, emisor = cfdi.NombreEmisor, total = cfdi.Total, tipo = cfdi.TipoDeComprobante });
            }
            catch (Exception ex)
            {
                errores.Add(new { archivo = Path.GetFileName(archivo), error = ex.Message });
            }
        }

        return Ok(new { total = exitosos.Count + errores.Count, exitosos, errores });
    }
}

public class ParsearRutaRequest
{
    public string Ruta { get; set; } = "";
}

public class ProcesarCarpetaRequest
{
    public string Directorio { get; set; } = "";
}
