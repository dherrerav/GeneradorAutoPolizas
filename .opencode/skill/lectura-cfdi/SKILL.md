---
name: lectura-cfdi
description: Use cuando necesites parsear, leer o extraer datos de archivos XML CFDI (Comprobante Fiscal Digital por Internet). Cubre CFDI 3.3, 4.0, complementos de pago (Pagos20) y nómina (nomina12). Namespace principal: http://www.sat.gob.mx/cfd/4
---

# Lectura de CFDI (Comprobante Fiscal Digital)

## Namespaces XML SAT

- CFDI 4.0: `http://www.sat.gob.mx/cfd/4`
- CFDI 3.3: `http://www.sat.gob.mx/cfd/3`
- Timbre Fiscal: `http://www.sat.gob.mx/TimbreFiscalDigital`
- Complemento Pago 2.0: `http://www.sat.gob.mx/Pagos20`
- Nómina 1.2: `http://www.sat.gob.mx/nomina12`
- Carta Porte: `http://www.sat.gob.mx/CartaPorte20`

## Estructura típica del XML

```xml
<cfdi:Comprobante xmlns:cfdi="http://www.sat.gob.mx/cfd/4"
    Version="4.0" Serie="A" Folio="123" Fecha="2025-01-15T12:00:00"
    TipoDeComprobante="I" FormaPago="01" MetodoPago="PPD"
    Moneda="MXN" TipoCambio="1" SubTotal="10000.00" Total="11600.00">
  <cfdi:Emisor Rfc="AAA010101AAA" Nombre="EMPRESA SA DE CV"/>
  <cfdi:Receptor Rfc="AAA010101AAB" Nombre="CLIENTE SA DE CV"
      UsoCFDI="G03" DomicilioFiscalReceptor="..." RegimenFiscalReceptor="601"/>
  <cfdi:Conceptos>
    <cfdi:Concepto ClaveProdServ="..." Cantidad="1" .../>
  </cfdi:Conceptos>
  <cfdi:Impuestos TotalImpuestosTrasladados="1600.00">
    <cfdi:Traslados>
      <cfdi:Traslado Base="10000.00" Impuesto="002" TipoFactor="Tasa"
          TasaOCuota="0.160000" Importe="1600.00"/>
    </cfdi:Traslados>
  </cfdi:Impuestos>
  <cfdi:Complemento>
    <tfd:TimbreFiscalDigital UUID="A3F2B8C1-..." .../>
  </cfdi:Complemento>
</cfdi:Comprobante>
```

## Reglas de parseo

1. Usar `XDocument.Load(rutaXml)` — nunca `XmlDocument`
2. Los namespaces se obtienen con `x.Name.NamespaceName`, no se asumen
3. El UUID está en `TimbreFiscalDigital/@UUID`
4. `TipoDeComprobante` determina: I=Ingreso, E=Egreso, P=Pago, N=Nómina
5. `SubTotal` y `Total` siempre vienen separados por `.` (punto decimal)
6. Complementos: buscar bajo `<cfdi:Complemento>` por namespace
7. El archivo XML original se referencia por `XmlRawPath`
8. Impuestos: usar existe `<cfdi:Impuestos>` y contar TotalImpuestosTrasladados
