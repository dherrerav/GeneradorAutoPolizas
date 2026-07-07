public class SDK_Cuenta
{
    private readonly SDK_Sesion _sesion;
    private List<CuentaInfo>? _catalogoCache;
    private readonly object _cacheLock = new();
    private static readonly System.Text.Encoding _encoding = System.Text.Encoding.GetEncoding("ISO-8859-1");

    public SDK_Cuenta(SDK_Sesion sesion)
    {
        _sesion = sesion;
    }

    private string? BuscarArchivoCuentas()
    {
        var empresa = _sesion.EmpresaAbierta;
        if (!string.IsNullOrWhiteSpace(empresa))
        {
            // Prevent basic path traversal
            if (empresa.Contains("..") || empresa.Contains("/") || empresa.Contains("\\"))
                return null;
            var ruta = Path.Combine("C:\\Compac\\Empresas", empresa, "cuentas.txt");
            if (File.Exists(ruta)) return ruta;
        }

        if (Directory.Exists("C:\\Compac\\Empresas"))
        {
            foreach (var dir in Directory.GetDirectories("C:\\Compac\\Empresas"))
            {
                var ruta = Path.Combine(dir, "cuentas.txt");
                if (File.Exists(ruta)) return ruta;
            }
        }

        return null;
    }

    private List<CuentaInfo> CargarCatalogo()
    {
        if (_catalogoCache != null) return _catalogoCache;

        lock (_cacheLock)
        {
            if (_catalogoCache != null) return _catalogoCache;

            var result = new List<CuentaInfo>();

            try
            {
                string? archivo = BuscarArchivoCuentas();
                if (archivo == null)
                {
                    Console.Error.WriteLine("[SDK_Cuenta] No se encontró cuentas.txt en C:\\Compac\\Empresas");
                    return result;
                }

                var lines = File.ReadAllLines(archivo, _encoding);
                foreach (var line in lines)
                {
                    if (line.Length < 11) continue;
                    if (line[0] != 'C' || line[1] != ' ' || line[2] != ' ') continue;

                    var codigo = line.Substring(3, 8).Trim();
                    var nombre = line.Length >= 91 ? line.Substring(21, 70).Trim() : "";

                    if (!string.IsNullOrEmpty(codigo))
                    {
                        result.Add(new CuentaInfo
                        {
                            Codigo = codigo,
                            Nombre = nombre
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[SDK_Cuenta] Error al cargar catálogo: {ex.Message}");
                return result;
            }

            _catalogoCache = result;
            return result;
        }
    }

    public List<CuentaInfo> Buscar(string query)
    {
        if (string.IsNullOrWhiteSpace(query)) return new List<CuentaInfo>();

        var catalogo = CargarCatalogo();
        if (catalogo.Count == 0) return catalogo;

        var upperQuery = query.ToUpperInvariant();

        return catalogo
            .Where(c => c.Codigo.Contains(upperQuery) || c.Nombre.ToUpperInvariant().Contains(upperQuery))
            .Take(50)
            .ToList();
    }

    public CuentaInfo? BuscarPorCodigo(string codigo)
    {
        if (string.IsNullOrWhiteSpace(codigo)) return null;

        var catalogo = CargarCatalogo();
        return catalogo.FirstOrDefault(c =>
            c.Codigo.Equals(codigo.Trim(), StringComparison.OrdinalIgnoreCase));
    }
}

public class CuentaInfo
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
}