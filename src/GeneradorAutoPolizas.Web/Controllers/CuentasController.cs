using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/cuentas")]
public class CuentasController : ControllerBase
{
    private readonly MapeoCuentas _mapeo;
    private readonly SDK_Cuenta _sdkCuenta;

    public CuentasController(MapeoCuentas mapeo, SDK_Cuenta sdkCuenta)
    {
        _mapeo = mapeo;
        _sdkCuenta = sdkCuenta;
    }

    [HttpGet("mapeo")]
    public IActionResult GetMapeo()
    {
        return Ok(_mapeo.ObtenerConfig());
    }

    [HttpPut("mapeo")]
    public IActionResult UpdateMapeo([FromBody] MapeoConfig config)
    {
        try
        {
            _mapeo.ActualizarConfig(config);
            return Ok(new { mensaje = "Configuración guardada" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("buscar")]
    public IActionResult BuscarCuentas([FromQuery] string q)
    {
        try
        {
            var resultados = _sdkCuenta.Buscar(q ?? "");
            return Ok(resultados);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
