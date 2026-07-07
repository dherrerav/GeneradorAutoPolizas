namespace GeneradorAutoPolizas.Web.Models;

public class MovimientoArchivo
{
    public string Cuenta { get; set; } = "";
    public string Referencia { get; set; } = "";
    public int Tipo { get; set; }
    public decimal Importe { get; set; }
}
