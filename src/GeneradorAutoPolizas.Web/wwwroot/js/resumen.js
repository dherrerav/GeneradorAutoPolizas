const TIPOS_POLIZA = { 'I': 1, 'E': 2, 'P': 3, 'N': 3, 'T': 3 };
const NOMBRES_TIPO = { 1: 'INGRESOS', 2: 'EGRESOS', 3: 'DIARIO' };
const DESCRIPCIONES_CUENTAS = {
  '1000001': 'CAJA', '1020001': 'BANCOS', '1050001': 'CLIENTES',
  '1190001': 'IVA ACREDITABLE', '2090001': 'IVA POR PAGAR',
  '2100001': 'PROVEEDORES', '4010001': 'INGRESOS POR VENTAS',
  '6010001': 'GASTOS DE OPERACIÓN'
};

document.addEventListener('DOMContentLoaded', () => {
  const cfdisData = sessionStorage.getItem('cfdis');
  if (!cfdisData) {
    window.location.href = '/pages/seleccion-xml.html';
    return;
  }

  const cfdis = JSON.parse(cfdisData);
  const batchMode = cfdis.length > 1;
  let resultados = cfdis.map(() => null);

  if (batchMode) {
    document.getElementById('batchSection').classList.remove('hidden');
    document.querySelector('h3:first-of-type').closest('.bg-white')?.classList.add('hidden');
    renderBatchTable(cfdis);
    cargarPreviewsBatch(cfdis, resultados);
  } else {
    const cfdi = cfdis[0];
    const tipoPoliza = cfdi.tipoPolizaSeleccionado || 3;
    cargarPreview(cfdi, tipoPoliza);
  }

  document.getElementById('btnCrear').addEventListener('click', async () => {
    if (batchMode) {
      await crearBatch(cfdis, resultados);
    } else {
      await crearIndividual(cfdis[0]);
    }
  });

  document.getElementById('btnCancelar').addEventListener('click', () => {
    window.location.href = '/';
  });
});

async function cargarPreview(cfdi, tipoPoliza) {
  document.getElementById('loading').classList.add('hidden');
  document.getElementById('content').classList.remove('hidden');

  document.getElementById('fileName').textContent = cfdi.xmlRawPath?.split(/[/\\]/).pop() || 'Archivo XML';
  document.getElementById('fileUuid').textContent = cfdi.uuid || 'N/A';
  document.getElementById('emisor').textContent = `${cfdi.nombreEmisor} (${cfdi.rfcEmisor})`;
  document.getElementById('receptor').textContent = `${cfdi.nombreReceptor} (${cfdi.rfcReceptor})`;
  document.getElementById('total').textContent = `$${Number(cfdi.total).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`;
  document.getElementById('tipoPolizaBadge').textContent = NOMBRES_TIPO[tipoPoliza] || 'DIARIO';
  document.getElementById('concepto').textContent = `CFDI UUID: ${cfdi.uuid} - ${cfdi.nombreEmisor}`;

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
      <td class="px-4 py-3">${DESCRIPCIONES_CUENTAS[m.codigoCuenta] || ''}</td>
      <td class="px-4 py-3"><span class="text-xs px-2 py-1 rounded-full ${m.tipoMovto === 1 ? 'bg-red-100 text-red-700' : 'bg-green-100 text-green-700'}">${m.tipoMovto === 1 ? 'CARGO' : 'ABONO'}</span></td>
      <td class="px-4 py-3 text-right font-mono">$${Number(m.importe).toLocaleString('es-MX', { minimumFractionDigits: 2 })}</td>
    `;
    tbody.appendChild(tr);
  });
}

function renderBatchTable(cfdis) {
  document.getElementById('loading').classList.add('hidden');
  document.getElementById('content').classList.remove('hidden');

  const tbody = document.getElementById('batchBody');
  tbody.innerHTML = '';
  cfdis.forEach((cfdi, i) => {
    const tipo = cfdi.tipoPolizaSeleccionado || TIPOS_POLIZA[cfdi.tipoDeComprobante] || 3;
    const tr = document.createElement('tr');
    tr.className = 'border-b border-gray-100';
    tr.dataset.index = i;
    tr.innerHTML = `
      <td class="px-4 py-3"><input type="checkbox" class="batch-checkbox" checked data-index="${i}"></td>
      <td class="px-4 py-3">${cfdi.xmlRawPath?.split(/[/\\]/).pop() || 'XML'}</td>
      <td class="px-4 py-3"><span class="text-xs px-2 py-1 rounded-full bg-blue-100 text-blue-700">${NOMBRES_TIPO[tipo]}</span></td>
      <td class="px-4 py-3 text-right">$${Number(cfdi.total).toLocaleString('es-MX', { minimumFractionDigits: 2 })}</td>
      <td class="px-4 py-3 status-col">⏳ Pendiente</td>
    `;
    tbody.appendChild(tr);
  });

  document.getElementById('selectAll').addEventListener('change', (e) => {
    document.querySelectorAll('.batch-checkbox').forEach(cb => cb.checked = e.target.checked);
  });
}

async function cargarPreviewsBatch(cfdis, resultados) {
  for (let i = 0; i < cfdis.length; i++) {
    const cfdi = cfdis[i];
    const tipo = cfdi.tipoPolizaSeleccionado || TIPOS_POLIZA[cfdi.tipoDeComprobante] || 3;
    try {
      const preview = await API.post('/api/poliza/preview', { cfdi, tipoPoliza: tipo });
      resultados[i] = preview;
      const row = document.querySelector(`#batchBody tr[data-index="${i}"] .status-col`);
      if (row) {
        row.textContent = '✅ Listo';
        row.className = 'px-4 py-3 status-col text-green-600';
      }
    } catch (e) {
      const row = document.querySelector(`#batchBody tr[data-index="${i}"] .status-col`);
      if (row) {
        row.textContent = '❌ Error';
        row.className = 'px-4 py-3 status-col text-red-600';
      }
    }
  }
}

async function crearIndividual(cfdi) {
  const btn = document.getElementById('btnCrear');
  btn.disabled = true;
  btn.textContent = 'Creando...';
  const resultBox = document.getElementById('resultBox');

  try {
    const tipoPoliza = cfdi.tipoPolizaSeleccionado || TIPOS_POLIZA[cfdi.tipoDeComprobante] || 3;
    const res = await API.post('/api/poliza/crear', { cfdi, tipoPoliza });
    resultBox.className = 'p-4 rounded-lg text-sm bg-green-50 text-green-700 border border-green-200';
    resultBox.textContent = `✅ ${res.mensaje}`;
    resultBox.classList.remove('hidden');
    btn.textContent = '✓ Creada';
    sessionStorage.removeItem('cfdis');
  } catch (e) {
    resultBox.className = 'p-4 rounded-lg text-sm bg-red-50 text-red-700 border border-red-200';
    resultBox.textContent = `❌ ${typeof e === 'string' ? e : 'Error al crear póliza'}`;
    resultBox.classList.remove('hidden');
    btn.disabled = false;
    btn.textContent = 'Crear Póliza &raquo;';
  }
}

async function crearBatch(cfdis, resultados) {
  const btn = document.getElementById('btnCrear');
  btn.disabled = true;
  btn.textContent = 'Creando...';

  let creadas = 0;
  let errores = 0;

  for (let i = 0; i < cfdis.length; i++) {
    const checkbox = document.querySelector(`#batchBody tr[data-index="${i}"] .batch-checkbox`);
    if (!checkbox || !checkbox.checked) continue;

    const cfdi = cfdis[i];
    const tipo = cfdi.tipoPolizaSeleccionado || TIPOS_POLIZA[cfdi.tipoDeComprobante] || 3;
    const statusCol = document.querySelector(`#batchBody tr[data-index="${i}"] .status-col`);

    try {
      statusCol.textContent = '⏳ Creando...';
      await API.post('/api/poliza/crear', { cfdi, tipoPoliza: tipo });
      statusCol.textContent = '✅ Creada';
      statusCol.className = 'px-4 py-3 status-col text-green-600';
      creadas++;
    } catch (e) {
      statusCol.textContent = '❌ Error';
      statusCol.className = 'px-4 py-3 status-col text-red-600';
      errores++;
    }
  }

  const resultBox = document.getElementById('resultBox');
  resultBox.className = 'p-4 rounded-lg text-sm border';
  if (errores === 0) {
    resultBox.className += ' bg-green-50 text-green-700 border-green-200';
    resultBox.textContent = `✅ ${creadas} póliza(s) creada(s) correctamente`;
  } else {
    resultBox.className += ' bg-yellow-50 text-yellow-700 border-yellow-200';
    resultBox.textContent = `⚠️ ${creadas} creada(s), ${errores} error(es)`;
  }
  resultBox.classList.remove('hidden');
  btn.textContent = '✓ Procesado';
  sessionStorage.removeItem('cfdis');
}

function mostrarError(msg) {
  const resultBox = document.getElementById('resultBox');
  resultBox.className = 'p-4 rounded-lg text-sm bg-red-50 text-red-700 border border-red-200';
  resultBox.textContent = `❌ ${msg}`;
  resultBox.classList.remove('hidden');
}
