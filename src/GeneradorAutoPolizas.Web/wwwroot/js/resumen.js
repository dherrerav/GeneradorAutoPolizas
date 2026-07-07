const TIPOS_POLIZA = { 'I': 1, 'E': 2, 'P': 3, 'N': 3, 'T': 3 };
const NOMBRES_TIPO = { 1: 'INGRESOS', 2: 'EGRESOS', 3: 'DIARIO' };

document.addEventListener('DOMContentLoaded', () => {
  const cfdisData = sessionStorage.getItem('cfdis');
  if (!cfdisData) { window.location.href = '/pages/seleccion-xml.html'; return; }

  const cfdis = JSON.parse(cfdisData);
  const batchMode = cfdis.length > 1;
  let resultados = cfdis.map(() => null);

  if (batchMode) {
    document.getElementById('summaryCard').classList.add('hidden');
    document.getElementById('alertBox').classList.add('hidden');
    document.getElementById('btnCrear').classList.add('hidden');
    renderBatchTable(cfdis);
    cargarPreviewsBatch(cfdis, resultados);
  } else {
    const cfdi = cfdis[0];
    const tipoPoliza = cfdi.tipoPolizaSeleccionado || 3;
    cargarPreview(cfdi, tipoPoliza);
  }

  document.getElementById('btnCrear').addEventListener('click', async () => {
    if (batchMode) await crearBatch(cfdis, resultados);
    else await crearIndividual(cfdis[0]);
  });

  document.getElementById('btnVolver').addEventListener('click', () => window.location.href = '/');
  document.getElementById('btnBatchOk')?.addEventListener('click', () => window.location.href = '/');
});

async function cargarPreview(cfdi, tipoPoliza) {
  document.getElementById('summaryCard').classList.remove('hidden');
  document.getElementById('lblUuid').textContent = cfdi.uuid || 'N/A';
  document.getElementById('lblTipo').textContent = NOMBRES_TIPO[tipoPoliza] || 'DIARIO';
  document.getElementById('lblEmisor').textContent = cfdi.nombreEmisor || 'N/A';
  document.getElementById('lblTotal').textContent = `$${Number(cfdi.total).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`;
  document.getElementById('lblConcepto').textContent = `CFDI UUID: ${cfdi.uuid} - ${cfdi.nombreEmisor}`;

  try {
    const preview = await API.post('/api/poliza/preview', { cfdi, tipoPoliza });
    renderMovimientos(preview.movimientos);
  } catch (e) {
    mostrarError(typeof e === 'string' ? e : 'Error al generar vista previa');
  }
}

function renderMovimientos(movimientos) {
  const tbody = document.getElementById('movimientosBody');
  tbody.innerHTML = '';
  movimientos.forEach(m => {
    const tr = document.createElement('tr');
    tr.className = 'border-b border-gray-100';
    tr.innerHTML = `
      <td class="px-4 py-3">${m.numMovto}</td>
      <td class="px-4 py-3 font-mono">${m.codigoCuenta}</td>
      <td class="px-4 py-3"><span class="text-xs px-2 py-1 rounded-full ${m.tipoMovto === 1 ? 'bg-red-100 text-red-700' : 'bg-green-100 text-green-700'}">${m.tipoMovto === 1 ? 'CARGO' : 'ABONO'}</span></td>
      <td class="px-4 py-3 text-right font-mono">$${Number(m.importe).toLocaleString('es-MX', { minimumFractionDigits: 2 })}</td>
    `;
    tbody.appendChild(tr);
  });
}

function renderBatchTable(cfdis) {
  document.getElementById('summaryCard').classList.add('hidden');
  const tbody = document.getElementById('batchBody');
  tbody.innerHTML = '';
  cfdis.forEach((cfdi, i) => {
    const tipo = cfdi.tipoPolizaSeleccionado || TIPOS_POLIZA[cfdi.tipoDeComprobante] || 3;
    const tr = document.createElement('tr');
    tr.className = 'border-b border-gray-100';
    tr.dataset.index = i;
    tr.innerHTML = `
      <td class="px-4 py-3">${i + 1}</td>
      <td class="px-4 py-3 text-xs font-mono">${(cfdi.uuid || '?').substring(0, 8)}...</td>
      <td class="px-4 py-3 text-sm truncate max-w-[200px]">${cfdi.nombreEmisor || ''}</td>
      <td class="px-4 py-3 text-right text-sm">$${Number(cfdi.total).toLocaleString('es-MX', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}</td>
      <td class="px-4 py-3 status-col text-gray-400 text-sm">Pendiente</td>
      <td class="px-4 py-3 folio-col text-gray-400 text-sm">-</td>
    `;
    tbody.appendChild(tr);
  });
  document.getElementById('batchResult').classList.remove('hidden');
}

async function cargarPreviewsBatch(cfdis, resultados) {
  for (let i = 0; i < cfdis.length; i++) {
    const cfdi = cfdis[i];
    const tipo = cfdi.tipoPolizaSeleccionado || TIPOS_POLIZA[cfdi.tipoDeComprobante] || 3;
    try {
      const preview = await API.post('/api/poliza/preview', { cfdi, tipoPoliza: tipo });
      resultados[i] = preview;
      const row = document.querySelector(`#batchBody tr[data-index="${i}"] .status-col`);
      if (row) { row.textContent = '✅ Listo'; row.className = 'px-4 py-3 status-col text-green-600 text-sm'; }
    } catch (e) {
      const row = document.querySelector(`#batchBody tr[data-index="${i}"] .status-col`);
      if (row) { row.textContent = '❌ Error'; row.className = 'px-4 py-3 status-col text-red-600 text-sm'; }
    }
  }
}

async function crearIndividual(cfdi) {
  const btn = document.getElementById('btnCrear');
  btn.disabled = true;
  btn.innerHTML = 'Creando...';
  const alertBox = document.getElementById('alertBox');

  try {
    const tipoPoliza = cfdi.tipoPolizaSeleccionado || TIPOS_POLIZA[cfdi.tipoDeComprobante] || 3;
    const res = await API.post('/api/poliza/crear', { cfdi, tipoPoliza });
    alertBox.className = 'mt-6 p-4 rounded-lg border text-sm bg-green-50 text-green-700 border-green-200';
    alertBox.textContent = `✅ ${res.mensaje}`;
    alertBox.classList.remove('hidden');
    btn.textContent = '✓ Creada';
    sessionStorage.removeItem('cfdis');
  } catch (e) {
    alertBox.className = 'mt-6 p-4 rounded-lg border text-sm bg-red-50 text-red-700 border-red-200';
    alertBox.textContent = `❌ ${typeof e === 'string' ? e : 'Error al crear póliza'}`;
    alertBox.classList.remove('hidden');
    btn.disabled = false;
    btn.textContent = 'Crear Póliza';
  }
}

async function crearBatch(cfdis, resultados) {
  const btn = document.getElementById('btnCrear');
  const btnVolver = document.getElementById('btnVolver');
  btn.disabled = true;
  btn.textContent = 'Creando...';

  let creadas = 0, errores = 0;

  for (let i = 0; i < cfdis.length; i++) {
    const cfdi = cfdis[i];
    const tipo = cfdi.tipoPolizaSeleccionado || TIPOS_POLIZA[cfdi.tipoDeComprobante] || 3;
    const statusCol = document.querySelector(`#batchBody tr[data-index="${i}"] .status-col`);
    const folioCol = document.querySelector(`#batchBody tr[data-index="${i}"] .folio-col`);

    try {
      if (statusCol) { statusCol.textContent = '⏳ Creando...'; statusCol.className = 'px-4 py-3 status-col text-amber-600 text-sm'; }
      const res = await API.post('/api/poliza/crear', { cfdi, tipoPoliza: tipo });
      if (statusCol) { statusCol.textContent = '✅ Creada'; statusCol.className = 'px-4 py-3 status-col text-green-600 text-sm'; }
      if (folioCol) { folioCol.textContent = res.folio; folioCol.className = 'px-4 py-3 folio-col text-gray-900 font-mono text-sm'; }
      creadas++;
    } catch (e) {
      if (statusCol) { statusCol.textContent = '❌ Error'; statusCol.className = 'px-4 py-3 status-col text-red-600 text-sm'; }
      errores++;
    }
  }

  const alertBox = document.getElementById('alertBox');
  if (errores === 0) {
    alertBox.className = 'mt-6 p-4 rounded-lg border text-sm bg-green-50 text-green-700 border-green-200';
    alertBox.textContent = `✅ ${creadas} póliza(s) creada(s) correctamente`;
  } else {
    alertBox.className = 'mt-6 p-4 rounded-lg border text-sm bg-yellow-50 text-yellow-700 border-yellow-200';
    alertBox.textContent = `⚠️ ${creadas} creada(s), ${errores} error(es)`;
  }
  alertBox.classList.remove('hidden');
  btn.textContent = '✓ Procesado';
  btnVolver.textContent = 'Volver al inicio';
  sessionStorage.removeItem('cfdis');
}

function mostrarError(msg) {
  const alertBox = document.getElementById('alertBox');
  alertBox.className = 'mt-6 p-4 rounded-lg border text-sm bg-red-50 text-red-700 border-red-200';
  alertBox.textContent = `❌ ${msg}`;
  alertBox.classList.remove('hidden');
}
