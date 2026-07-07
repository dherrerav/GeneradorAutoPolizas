using System.Text.Json;

public class LogPolizas
{
    private readonly string _logDir;
    private readonly string _logPath;

    public LogPolizas()
    {
        _logDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "GeneradorAutoPolizas");
        Directory.CreateDirectory(_logDir);
        _logPath = Path.Combine(_logDir, "log_polizas.txt");
    }

    public void Registrar(string empresa, string uuid, int tipoPoliza, int folio, decimal total, bool exitoso, string? error = null)
    {
        var tipo = tipoPoliza switch { 1 => "INGRESOS", 2 => "EGRESOS", _ => "DIARIO" };
        var linea = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {empresa} | UUID:{uuid} | {tipo} | Folio:{folio} | ${total:F2} | {(exitoso ? "OK" : "ERROR")} {error}";
        File.AppendAllText(_logPath, linea + Environment.NewLine);
    }

    public List<LogEntry> ObtenerLogs(int max = 50)
    {
        if (!File.Exists(_logPath))
            return new List<LogEntry>();

        return File.ReadAllLines(_logPath)
            .Reverse()
            .Take(max)
            .Select(linea =>
            {
                var parts = linea.Split('|');
                return new LogEntry
                {
                    Linea = linea,
                    Fecha = parts.Length > 0 ? parts[0].Trim() : "",
                    Empresa = parts.Length > 1 ? parts[1].Trim() : "",
                    UUID = parts.Length > 2 ? parts[2].Replace("UUID:", "").Trim() : "",
                    Tipo = parts.Length > 3 ? parts[3].Trim() : "",
                    Folio = parts.Length > 4 ? parts[4].Replace("Folio:", "").Trim() : "",
                    Total = parts.Length > 5 ? parts[5].Trim() : "",
                    Estado = parts.Length > 6 ? parts[6].Trim() : ""
                };
            })
            .ToList();
    }

    public string ObtenerRutaLog() => _logPath;
}

public class LogEntry
{
    public string Linea { get; set; } = string.Empty;
    public string Fecha { get; set; } = string.Empty;
    public string Empresa { get; set; } = string.Empty;
    public string UUID { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string Folio { get; set; } = string.Empty;
    public string Total { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
}
