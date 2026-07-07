using GeneradorAutoPolizas.Web.Models;

public class SDK_Poliza
{
    private readonly SDK_Sesion _sesion;
    private readonly MapeoCuentas _mapeo;

    public SDK_Poliza(SDK_Sesion sesion, MapeoCuentas mapeo)
    {
        _sesion = sesion;
        _mapeo = mapeo;
    }

    public List<MovimientoPolizaInfo> GenerarPreview(CfdiInfo cfdi, int tipoPoliza)
    {
        return _mapeo.GenerarMovimientos(cfdi, tipoPoliza);
    }

    public int CrearPoliza(CfdiInfo cfdi, int tipoPoliza, List<MovimientoPolizaInfo> movimientos, int? folio = null, string? concepto = null)
    {
        if (!_sesion.ConexionActiva)
            throw new Exception("No hay conexión activa con Contpaqi");

        var tipoPolizaCom = Type.GetTypeFromProgID("SDKCONTPAQNG.TSdkPoliza") ?? throw new Exception("SDK Poliza COM no disponible");
        dynamic poliza = Activator.CreateInstance(tipoPolizaCom)!;
        poliza.setSesion(_sesion.ObtenerSesion());
        poliza.iniciarInfo();

        poliza.Tipo = tipoPoliza;
        poliza.Clase = 1;
        poliza.Impresa = 0;
        poliza.Fecha = cfdi.Fecha;
        poliza.SistOrigen = 1;
        poliza.Ajuste = 0;
        poliza.Concepto = concepto ?? $"CFDI UUID: {cfdi.UUID} - {cfdi.NombreEmisor}";

        try { poliza.Periodo = cfdi.Fecha.Month; } catch { }
        try { poliza.Ejercicio = cfdi.Fecha.Year; } catch { }
        if (folio.HasValue) try { poliza.Numero = folio.Value; } catch { Console.Error.WriteLine($"[SDK_Poliza] No se pudo asignar Numero={folio}"); }

        foreach (var mov in movimientos)
        {
            var tipoMov = Type.GetTypeFromProgID("SDKCONTPAQNG.TSdkMovimientoPoliza") ?? throw new Exception("SDK Movimiento COM no disponible");
            dynamic movto = Activator.CreateInstance(tipoMov)!;
            movto.setSesion(_sesion.ObtenerSesion());
            movto.iniciarInfo();
            movto.NumMovto = mov.NumMovto;
            movto.CodigoCuenta = mov.CodigoCuenta;
            movto.TipoMovto = mov.TipoMovto;
            movto.Importe = mov.Importe;
            movto.ImporteME = mov.ImporteME;
            movto.Diario = 0;
            movto.SegmentoNegocio = "0";
            movto.Referencia = mov.Referencia;

            int r = poliza.agregaMovimiento(movto);
            if (r == 0)
                throw new Exception($"Error al agregar movimiento {mov.NumMovto}: {poliza.getMensajeError()}");
        }

        int resultado = poliza.crea();
        if (resultado == 0)
            throw new Exception($"Error al crear póliza: {poliza.getMensajeError()}");

        return poliza.Id;
    }

    public (int Id, int Folio) CrearPolizaDesdeArchivo(PolizaArchivo polizaArch)
    {
        var movs = new List<MovimientoPolizaInfo>();
        int num = 0;
        foreach (var m in polizaArch.Movimientos)
        {
            num++;
            if (string.IsNullOrWhiteSpace(m.Cuenta))
                throw new Exception($"Movimiento {num}: código de cuenta vacío");
            movs.Add(new MovimientoPolizaInfo
            {
                NumMovto = num,
                CodigoCuenta = m.Cuenta,
                TipoMovto = m.Tipo == 0 ? 1 : 2,
                Importe = m.Importe,
                ImporteME = 0,
                Referencia = m.Referencia
            });
        }

        var uuid = polizaArch.UUID ?? Guid.NewGuid().ToString();
        var cfdi = new CfdiInfo
        {
            UUID = uuid,
            Fecha = polizaArch.Fecha,
            NombreEmisor = "IMPORTADO",
            Total = polizaArch.Movimientos.Sum(x => x.Importe)
        };

        var tipoTexto = polizaArch.TipoPoliza switch { 1 => "INGRESOS", 2 => "EGRESOS", 3 => "DIARIO", _ => $"T{polizaArch.TipoPoliza}" };
        var concepto = string.IsNullOrWhiteSpace(polizaArch.Concepto)
            ? $"IMPORTADO {uuid}"
            : $"[{tipoTexto}] {polizaArch.Concepto}";
        var id = CrearPoliza(cfdi, 3, movs, polizaArch.Folio, concepto);
        return (id, polizaArch.Folio);
    }
}
