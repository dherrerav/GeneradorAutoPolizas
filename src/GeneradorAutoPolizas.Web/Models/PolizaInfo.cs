namespace GeneradorAutoPolizas.Web.Models;

public class PolizaInfo
{
    public int Tipo { get; set; }
    public DateTime Fecha { get; set; }
    public string Concepto { get; set; } = string.Empty;
    public int Clase { get; set; } = 1;
    public int Impresa { get; set; }
    public List<MovimientoPolizaInfo> Movimientos { get; set; } = new();
}

public class MovimientoPolizaInfo
{
    public int NumMovto { get; set; }
    public string CodigoCuenta { get; set; } = string.Empty;
    public int TipoMovto { get; set; }
    public decimal Importe { get; set; }
    public decimal ImporteME { get; set; }
    public string Referencia { get; set; } = string.Empty;
}
