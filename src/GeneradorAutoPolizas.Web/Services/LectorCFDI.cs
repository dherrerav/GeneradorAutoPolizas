using System.Xml.Linq;
using GeneradorAutoPolizas.Web.Models;

public static class LectorCFDI
{
    private static readonly XNamespace cfdi33 = "http://www.sat.gob.mx/cfd/3";
    private static readonly XNamespace cfdi40 = "http://www.sat.gob.mx/cfd/4";
    private static readonly XNamespace tfd = "http://www.sat.gob.mx/TimbreFiscalDigital";
    private static readonly XNamespace pagos20 = "http://www.sat.gob.mx/Pagos20";
    private static readonly XNamespace nomina12 = "http://www.sat.gob.mx/nomina12";

    public static CfdiInfo Leer(string rutaXml)
    {
        var doc = XDocument.Load(rutaXml);
        var comp = doc.Root ?? throw new Exception("XML sin elemento raíz");

        var ns = comp.GetNamespaceOfPrefix("cfdi") ?? comp.Name.Namespace;
        var info = new CfdiInfo
        {
            Version = Atributo(comp, "Version") ?? "",
            Serie = Atributo(comp, "Serie") ?? "",
            Folio = Atributo(comp, "Folio") ?? "",
            Fecha = DateTime.Parse(Atributo(comp, "Fecha") ?? DateTime.Now.ToString("o")),
            TipoDeComprobante = Atributo(comp, "TipoDeComprobante") ?? "",
            FormaPago = Atributo(comp, "FormaPago") ?? "",
            MetodoPago = Atributo(comp, "MetodoPago") ?? "",
            Moneda = Atributo(comp, "Moneda") ?? "MXN",
            TipoCambio = decimal.Parse(Atributo(comp, "TipoCambio") ?? "1"),
            SubTotal = decimal.Parse(Atributo(comp, "SubTotal") ?? "0"),
            Total = decimal.Parse(Atributo(comp, "Total") ?? "0"),
            Descuento = decimal.Parse(Atributo(comp, "Descuento") ?? "0"),
            XmlRawPath = rutaXml
        };

        var emisor = comp.Element(ns + "Emisor");
        if (emisor != null)
        {
            info.RfcEmisor = Atributo(emisor, "Rfc") ?? "";
            info.NombreEmisor = Atributo(emisor, "Nombre") ?? "";
        }

        var receptor = comp.Element(ns + "Receptor");
        if (receptor != null)
        {
            info.RfcReceptor = Atributo(receptor, "Rfc") ?? "";
            info.NombreReceptor = Atributo(receptor, "Nombre") ?? "";
            info.UsoCfdi = Atributo(receptor, "UsoCFDI") ?? "";
        }

        var impuestos = comp.Element(ns + "Impuestos");
        if (impuestos != null)
        {
            info.TotalImpuestosTrasladados = decimal.Parse(Atributo(impuestos, "TotalImpuestosTrasladados") ?? "0");
            info.TotalImpuestosRetenidos = decimal.Parse(Atributo(impuestos, "TotalImpuestosRetenidos") ?? "0");
        }

        var timbre = doc.Descendants(tfd + "TimbreFiscalDigital").FirstOrDefault();
        if (timbre != null)
            info.UUID = Atributo(timbre, "UUID") ?? "";

        return info;
    }

    private static string? Atributo(XElement el, string nombre) => el.Attribute(nombre)?.Value;
}
