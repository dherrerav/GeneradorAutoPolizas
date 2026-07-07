namespace GeneradorAutoPolizas.Web.Models;

public class CfdiInfo
{
    public string UUID { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string Serie { get; set; } = string.Empty;
    public string Folio { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public string TipoDeComprobante { get; set; } = string.Empty;
    public string FormaPago { get; set; } = string.Empty;
    public string MetodoPago { get; set; } = string.Empty;
    public string UsoCfdi { get; set; } = string.Empty;
    public string CondicionesDePago { get; set; } = string.Empty;
    public string RfcEmisor { get; set; } = string.Empty;
    public string NombreEmisor { get; set; } = string.Empty;
    public string RfcReceptor { get; set; } = string.Empty;
    public string NombreReceptor { get; set; } = string.Empty;
    public decimal SubTotal { get; set; }
    public decimal Total { get; set; }
    public string Moneda { get; set; } = "MXN";
    public decimal TipoCambio { get; set; } = 1;
    public decimal Descuento { get; set; }
    public decimal TotalImpuestosTrasladados { get; set; }
    public decimal TotalImpuestosRetenidos { get; set; }
    public List<ImpuestoInfo> Traslados { get; set; } = new();
    public List<ImpuestoInfo> Retenciones { get; set; } = new();
    public string XmlRawPath { get; set; } = string.Empty;
}

public class ImpuestoInfo
{
    public string Impuesto { get; set; } = string.Empty;
    public string TipoFactor { get; set; } = string.Empty;
    public decimal TasaOCuota { get; set; }
    public decimal Importe { get; set; }
}
