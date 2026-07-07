using System.Text.Json;
using GeneradorAutoPolizas.Web.Models;

public class MapeoCuentas
{
    private MapeoConfig _config;

    public MapeoCuentas()
    {
        _config = CargarDefault();
    }

    private static MapeoConfig CargarDefault()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Config", "MapeoCuentasDefault.json");
        if (!File.Exists(path))
            return new MapeoConfig();
        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<MapeoConfig>(json) ?? new MapeoConfig();
    }

    public List<MovimientoPolizaInfo> GenerarMovimientos(CfdiInfo cfdi, int tipoPoliza)
    {
        var movs = new List<MovimientoPolizaInfo>();
        var cuentas = _config.Cuentas;

        string tipoCfdi = cfdi.TipoDeComprobante;

        if (tipoCfdi == "P" || tipoPoliza == 3)
        {
            movs.Add(new MovimientoPolizaInfo { NumMovto = 1, CodigoCuenta = cuentas["PAGO"]["cargoBancos"], TipoMovto = 1, Importe = cfdi.Total });
            movs.Add(new MovimientoPolizaInfo { NumMovto = 2, CodigoCuenta = cuentas["PAGO"]["abonoClientes"], TipoMovto = 2, Importe = cfdi.Total });
            if (cfdi.TotalImpuestosTrasladados > 0)
            {
                movs.Add(new MovimientoPolizaInfo { NumMovto = 3, CodigoCuenta = cuentas["PAGO"]["abonoIVAPorPagar"], TipoMovto = 2, Importe = cfdi.TotalImpuestosTrasladados, Referencia = "IVA" });
                movs.Add(new MovimientoPolizaInfo { NumMovto = 4, CodigoCuenta = cuentas["PAGO"]["cargoIVAAcreditable"], TipoMovto = 1, Importe = cfdi.TotalImpuestosTrasladados, Referencia = "IVA" });
            }
        }
        else if (tipoCfdi == "I" || tipoPoliza == 1)
        {
            movs.Add(new MovimientoPolizaInfo { NumMovto = 1, CodigoCuenta = cuentas["INGRESOS"]["cargo"], TipoMovto = 1, Importe = cfdi.Total });
            movs.Add(new MovimientoPolizaInfo { NumMovto = 2, CodigoCuenta = cuentas["INGRESOS"]["abonoIngresos"], TipoMovto = 2, Importe = cfdi.SubTotal });
            if (cfdi.TotalImpuestosTrasladados > 0)
                movs.Add(new MovimientoPolizaInfo { NumMovto = 3, CodigoCuenta = cuentas["INGRESOS"]["abonoIVA"], TipoMovto = 2, Importe = cfdi.TotalImpuestosTrasladados, Referencia = "IVA" });
        }
        else if (tipoCfdi == "E" || tipoPoliza == 2)
        {
            movs.Add(new MovimientoPolizaInfo { NumMovto = 1, CodigoCuenta = cuentas["EGRESOS"]["cargoGastos"], TipoMovto = 1, Importe = cfdi.SubTotal });
            if (cfdi.TotalImpuestosTrasladados > 0)
                movs.Add(new MovimientoPolizaInfo { NumMovto = 2, CodigoCuenta = cuentas["EGRESOS"]["cargoIVA"], TipoMovto = 1, Importe = cfdi.TotalImpuestosTrasladados, Referencia = "IVA" });
            var numMov = movs.Count + 1;
            movs.Add(new MovimientoPolizaInfo { NumMovto = numMov, CodigoCuenta = cuentas["EGRESOS"]["abono"], TipoMovto = 2, Importe = cfdi.Total });
        }

        return movs;
    }

    public string ObtenerDescripcionCuenta(string codigo)
    {
        return _config.Descripciones?.TryGetValue(codigo, out var desc) == true ? desc : codigo;
    }

    public MapeoConfig ObtenerConfig() => _config;

    public void ActualizarConfig(MapeoConfig config)
    {
        _config = config;
        Guardar();
    }

    private void Guardar()
    {
        var dir = Path.Combine(AppContext.BaseDirectory, "Config");
        Directory.CreateDirectory(dir);
        var path = Path.Combine(dir, "MapeoCuentasDefault.json");
        File.WriteAllText(path, JsonSerializer.Serialize(_config, new JsonSerializerOptions { WriteIndented = true }));
    }
}

public class MapeoConfig
{
    public Dictionary<string, Dictionary<string, string>> Cuentas { get; set; } = new();
    public Dictionary<string, string> Descripciones { get; set; } = new();
}
