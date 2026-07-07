using System.Globalization;
using System.Text.RegularExpressions;
using GeneradorAutoPolizas.Web.Models;

public partial class LectorPolizaArchivo
{
    private static readonly Regex UuidRegex = UuidPattern();

    public List<PolizaArchivo> LeerArchivo(string ruta)
    {
        var polizas = new List<PolizaArchivo>();
        PolizaArchivo? actual = null;

        foreach (var rawLine in File.ReadLines(ruta))
        {
            var line = rawLine.TrimEnd('\r', '\n');
            if (line.Length == 0) continue;

            if (line[0] == 'P')
            {
                if (actual != null)
                    polizas.Add(actual);
                actual = ParsearHeader(line);
            }
            else if (line[0] == 'M' && actual != null)
            {
                var mov = ParsearMovimiento(line);
                if (mov != null)
                    actual.Movimientos.Add(mov);
            }
        }

        if (actual != null)
            polizas.Add(actual);

        return polizas;
    }

    private PolizaArchivo ParsearHeader(string line)
    {
        var p = new PolizaArchivo();

        if (line.Length >= 10)
        {
            var dateStr = line[3..11];
            if (DateTime.TryParseExact(dateStr, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fecha))
                p.Fecha = fecha;
        }

        if (line.Length > 15 && int.TryParse(line[15].ToString(), out var tipo))
            p.TipoPoliza = tipo;

        if (line.Length > 25)
        {
            var folioStr = line[24..26].Trim();
            if (int.TryParse(folioStr, out var folio))
                p.Folio = folio;
        }

        if (line.Length > 27 && int.TryParse(line[27].ToString(), out var clase))
            p.Clase = clase;

        if (line.Length > 29 && int.TryParse(line[29].ToString(), out var impresa))
            p.Impresa = impresa;

        if (line.Length > 40)
        {
            var conceptEnd = Math.Min(141, line.Length);
            p.Concepto = line[40..conceptEnd].Trim();
        }

        var uuidMatch = UuidRegex.Match(line);
        if (uuidMatch.Success)
            p.UUID = uuidMatch.Value;

        return p;
    }

    private MovimientoArchivo? ParsearMovimiento(string line)
    {
        var m = new MovimientoArchivo();

        if (line.Length < 11)
            return null;

        m.Cuenta = line[3..11].Trim();

        if (line.Length > 65 && int.TryParse(line[65].ToString(), out var tipo))
            m.Tipo = tipo;

        if (line.Length > 67)
        {
            var afterTipo = line[67..];
            var importeEnd = afterTipo.IndexOf(' ');
            var importeStr = importeEnd > 0 ? afterTipo[..importeEnd] : afterTipo.Trim();
            var normalized = importeStr.Replace(',', '.');
            if (decimal.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out var importe))
                m.Importe = importe;
        }

        m.Referencia = ExtractReference(line);

        return m;
    }

    private static string ExtractReference(string line)
    {
        if (line.Length < 30) return "";
        var raw = line[11..60].Trim();
        return raw;
    }

    [GeneratedRegex("[0-9A-Fa-f]{8}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{12}")]
    private static partial Regex UuidPattern();
}
