using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/sesion")]
public class SesionController : ControllerBase
{
    private readonly SDK_Sesion _sesion;

    public SesionController(SDK_Sesion sesion)
    {
        _sesion = sesion;
    }

    [HttpGet("status")]
    public IActionResult GetStatus()
    {
        return Ok(new
        {
            conectado = _sesion.ConexionActiva,
            usuarioIngresado = _sesion.UsuarioIngresado,
            empresaAbierta = _sesion.EmpresaAbierta
        });
    }

    [HttpPost("conectar")]
    public IActionResult Conectar()
    {
        try
        {
            var msg = _sesion.IniciarConexion();
            return Ok(new { mensaje = msg });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("firmar")]
    public IActionResult Firmar()
    {
        try
        {
            var msg = _sesion.FirmarUsuario();
            return Ok(new { mensaje = msg });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("empresas")]
    public IActionResult GetEmpresas()
    {
        try
        {
            var empresas = _sesion.ObtenerEmpresas();
            return Ok(empresas);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("abrir")]
    public IActionResult AbrirEmpresa([FromBody] AbrirEmpresaRequest request)
    {
        try
        {
            var msg = _sesion.AbrirEmpresa(request.Empresa);
            return Ok(new { mensaje = msg });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("cerrar")]
    public IActionResult Cerrar()
    {
        try
        {
            _sesion.CerrarEmpresa();
            _sesion.FinalizarConexion();
            return Ok(new { mensaje = "Sesión cerrada correctamente" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}

public class AbrirEmpresaRequest
{
    public string Empresa { get; set; } = string.Empty;
}
