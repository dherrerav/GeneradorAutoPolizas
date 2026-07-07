namespace GeneradorAutoPolizas.Web.Models;

public class PolizaArchivo
{
    public DateTime Fecha { get; set; }
    public int TipoPoliza { get; set; }
    public int Folio { get; set; }
    public int Clase { get; set; }
    public int Impresa { get; set; }
    public string Concepto { get; set; } = "";
    public string? UUID { get; set; }
    public List<MovimientoArchivo> Movimientos { get; set; } = new();
}
