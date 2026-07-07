using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/logs")]
public class LogsController : ControllerBase
{
    private readonly LogPolizas _log;

    public LogsController(LogPolizas log)
    {
        _log = log;
    }

    [HttpGet]
    public IActionResult GetLogs([FromQuery] int max = 50)
    {
        return Ok(_log.ObtenerLogs(max));
    }
}
