using GeneradorAutoPolizas.Web.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/poliza")]
public class PolizaController : ControllerBase
{
    private readonly SDK_Poliza _poliza;
    private readonly MapeoCuentas _mapeo;
    private readonly LogPolizas _log;
    private readonly SDK_Sesion _sesion;

    public PolizaController(SDK_Poliza poliza, MapeoCuentas mapeo, LogPolizas log, SDK_Sesion sesion)
    {
        _poliza = poliza;
        _mapeo = mapeo;
        _log = log;
        _sesion = sesion;
    }

    [HttpPost("preview")]
    public IActionResult Preview([FromBody] PreviewRequest request)
    {
        try
        {
            var movimientos = _mapeo.GenerarMovimientos(request.Cfdi, request.TipoPoliza);
            return Ok(new
            {
                cfdi = request.Cfdi,
                tipoPoliza = request.TipoPoliza,
                movimientos,
                concepto = $"CFDI UUID: {request.Cfdi.UUID} - {request.Cfdi.NombreEmisor}"
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("crear")]
    public IActionResult Crear([FromBody] CrearPolizaRequest request)
    {
        try
        {
            var movimientos = _mapeo.GenerarMovimientos(request.Cfdi, request.TipoPoliza);
            int idPoliza = _poliza.CrearPoliza(request.Cfdi, request.TipoPoliza, movimientos);

            _log.Registrar(
                empresa: _sesion.EmpresaAbierta,
                uuid: request.Cfdi.UUID,
                tipoPoliza: request.TipoPoliza,
                folio: idPoliza,
                total: request.Cfdi.Total,
                exitoso: true);

            return Ok(new
            {
                folio = idPoliza,
                mensaje = $"Póliza creada correctamente (ID: {idPoliza})"
            });
        }
        catch (Exception ex)
        {
            _log.Registrar(
                empresa: _sesion.EmpresaAbierta,
                uuid: request.Cfdi.UUID,
                tipoPoliza: request.TipoPoliza,
                folio: 0,
                total: request.Cfdi.Total,
                exitoso: false,
                error: ex.Message);

            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("batch")]
    public IActionResult Batch([FromBody] List<CrearPolizaRequest> requests)
    {
        var resultados = new List<BatchResult>();

        foreach (var req in requests)
        {
            try
            {
                var movimientos = _mapeo.GenerarMovimientos(req.Cfdi, req.TipoPoliza);
                int idPoliza = _poliza.CrearPoliza(req.Cfdi, req.TipoPoliza, movimientos);

                _log.Registrar(
                    empresa: _sesion.EmpresaAbierta,
                    uuid: req.Cfdi.UUID,
                    tipoPoliza: req.TipoPoliza,
                    folio: idPoliza,
                    total: req.Cfdi.Total,
                    exitoso: true);

                resultados.Add(new BatchResult
                {
                    Exitoso = true,
                    UUID = req.Cfdi.UUID,
                    Folio = idPoliza,
                    Mensaje = "Creada correctamente"
                });
            }
            catch (Exception ex)
            {
                _log.Registrar(
                    empresa: _sesion.EmpresaAbierta,
                    uuid: req.Cfdi.UUID,
                    tipoPoliza: req.TipoPoliza,
                    folio: 0,
                    total: req.Cfdi.Total,
                    exitoso: false,
                    error: ex.Message);

                resultados.Add(new BatchResult
                {
                    Exitoso = false,
                    UUID = req.Cfdi.UUID,
                    Folio = 0,
                    Mensaje = ex.Message
                });
            }
        }

        return Ok(new
        {
            total = resultados.Count,
            creadas = resultados.Count(r => r.Exitoso),
            errores = resultados.Count(r => !r.Exitoso),
            resultados
        });
    }

    [HttpGet("batch-progress")]
    public async Task BatchProgress(CancellationToken cancellationToken)
    {
        Response.Headers["Content-Type"] = "text/event-stream";
        Response.Headers["Cache-Control"] = "no-cache";
        Response.Headers["Connection"] = "keep-alive";

        for (int i = 1; i <= 100; i += 5)
        {
            if (cancellationToken.IsCancellationRequested) break;
            await Response.WriteAsync($"data: {{\"progreso\": {i}, \"mensaje\": \"Procesando... {i}%\"}}\n\n", cancellationToken);
            await Response.Body.FlushAsync(cancellationToken);
            await Task.Delay(300, cancellationToken);
        }

        await Response.WriteAsync("data: {\"progreso\": 100, \"mensaje\": \"Completado\"}\n\n", cancellationToken);
        await Response.Body.FlushAsync(cancellationToken);
    }
}

public class PreviewRequest
{
    public CfdiInfo Cfdi { get; set; } = new();
    public int TipoPoliza { get; set; }
}

public class CrearPolizaRequest
{
    public CfdiInfo Cfdi { get; set; } = new();
    public int TipoPoliza { get; set; }
}

public class BatchResult
{
    public bool Exitoso { get; set; }
    public string UUID { get; set; } = string.Empty;
    public int Folio { get; set; }
    public string Mensaje { get; set; } = string.Empty;
}
