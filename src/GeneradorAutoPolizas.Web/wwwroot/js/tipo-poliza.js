const TIPOS_POLIZA = { 'I': 1, 'E': 2, 'P': 3, 'N': 3, 'T': 3 };
const NOMBRES_TIPO = { 1: 'INGRESOS', 2: 'EGRESOS', 3: 'DIARIO' };

document.addEventListener('DOMContentLoaded', () => {
  const cfdisData = sessionStorage.getItem('cfdis');
  if (!cfdisData) {
    window.location.href = '/pages/seleccion-xml.html';
    return;
  }

  const cfdis = JSON.parse(cfdisData);
  const batchMode = cfdis.length > 1;

  if (batchMode) {
    window.location.href = '/pages/resumen.html';
    return;
  }

  const cfdi = cfdis[0];
  document.getElementById('loading').classList.add('hidden');
  document.getElementById('content').classList.remove('hidden');

  document.getElementById('fileName').textContent = `📄 ${cfdi.xmlRawPath?.split('/').pop() || cfdi.xmlRawPath?.split('\\').pop() || 'Archivo XML'}`;
  document.getElementById('fileUuid').textContent = `UUID: ${cfdi.uuid || 'N/A'}`;
  document.getElementById('fileTotal').textContent = `Total: $${Number(cfdi.total).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`;

  const tipoDetectado = TIPOS_POLIZA[cfdi.tipoDeComprobante] || 3;
  document.getElementById('detectedType').textContent = `Tipo detectado: ${NOMBRES_TIPO[tipoDetectado] || 'DIARIO'} (según CFDI tipo "${cfdi.tipoDeComprobante}")`;
  document.getElementById('cmbTipoPoliza').value = tipoDetectado;

  document.getElementById('btnContinuar').addEventListener('click', () => {
    cfdi.tipoPolizaSeleccionado = parseInt(document.getElementById('cmbTipoPoliza').value);
    sessionStorage.setItem('cfdis', JSON.stringify([cfdi]));
    window.location.href = '/pages/resumen.html';
  });
});
