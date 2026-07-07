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
}
