const TIPOS_POLIZA = { 'I': 1, 'E': 2, 'P': 3, 'N': 3, 'T': 3 };
const NOMBRES_TIPO = { 1: 'INGRESOS', 2: 'EGRESOS', 3: 'DIARIO' };

document.addEventListener('DOMContentLoaded', () => {
  const cfdisData = sessionStorage.getItem('cfdis');
  if (!cfdisData) { window.location.href = '/pages/seleccion-xml.html'; return; }

  const cfdis = JSON.parse(cfdisData);
  if (cfdis.length > 1) { window.location.href = '/pages/resumen.html'; return; }

  const cfdi = cfdis[0];
  const tipoDetectado = TIPOS_POLIZA[cfdi.tipoDeComprobante] || 3;

  document.querySelector(`input[name="tipo"][value="${tipoDetectado}"]`).checked = true;

  document.getElementById('btnContinuar').addEventListener('click', () => {
    const seleccionado = parseInt(document.querySelector('input[name="tipo"]:checked').value);
    cfdi.tipoPolizaSeleccionado = seleccionado;
    sessionStorage.setItem('cfdis', JSON.stringify([cfdi]));
    window.location.href = '/pages/resumen.html';
  });
});
