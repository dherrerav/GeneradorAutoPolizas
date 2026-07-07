let polizasData = [];
let archivoActual = '';

document.getElementById('btnListar').addEventListener('click', listarArchivos);
document.getElementById('selectAll').addEventListener('change', toggleSelectAll);
document.getElementById('btnImportar').addEventListener('click', importarSeleccionadas);

async function listarArchivos() {
  const dir = document.getElementById('dirSource').value.trim();
  if (!dir) return mostrarError('Ingrese un directorio');

  try {
    const data = await API.get(`/api/importacion/archivos?directorio=${encodeURIComponent(dir)}`);
    const container = document.getElementById('archivosContainer');
    const list = document.getElementById('archivosList');
    container.classList.remove('hidden');
    list.innerHTML = '';

    if (!data.archivos || data.archivos.length === 0) {
      list.innerHTML = '<p class="text-gray-500 text-sm">No se encontraron archivos pólizas*.txt</p>';
      return;
    }

    data.archivos.forEach(a => {
      const size = a.tamano > 1024 * 1024
        ? `${(a.tamano / 1024 / 1024).toFixed(1)} MB`
        : `${(a.tamano / 1024).toFixed(0)} KB`;
      const btn = document.createElement('button');
      btn.className = 'w-full text-left p-3 rounded-lg border border-gray-200 hover:border-blue-300 hover:bg-blue-50 transition-all';
      btn.innerHTML = `
        <div class="flex justify-between items-center">
          <span class="font-medium text-gray-900">${a.nombre}</span>
          <span class="text-xs text-gray-500">${size}</span>
        </div>
      `;
      btn.addEventListener('click', () => previewArchivo(a.ruta));
      list.appendChild(btn);
    });
  } catch (e) {
    mostrarError(e.message || e);
  }
}

async function previewArchivo(ruta) {
  archivoActual = ruta;
  document.getElementById('stepPreview').classList.remove('hidden');
  document.getElementById('polizasBody').innerHTML = '<tr><td colspan="8" class="text-center py-4 text-gray-500">Cargando...</td></tr>';

  try {
    const data = await API.get(`/api/importacion/preview?ruta=${encodeURIComponent(ruta)}`);
    polizasData = data.polizas;

    document.getElementById('totalBadge').textContent = `${data.totalPolizas} pólizas`;
    document.getElementById('totalBadge').classList.remove('hidden');

    const tbody = document.getElementById('polizasBody');
    tbody.innerHTML = '';

    polizasData.forEach((p, i) => {
      const total = p.totalCargos;
      const tr = document.createElement('tr');
      tr.className = 'border-b border-gray-100 hover:bg-gray-50';
      tr.innerHTML = `
        <td class="px-3 py-2"><input type="checkbox" class="poliza-check w-4 h-4 text-blue-600 rounded border-gray-300" data-index="${i}" checked></td>
        <td class="px-3 py-2 text-gray-900 whitespace-nowrap">${p.fecha}</td>
        <td class="px-3 py-2">
          <span class="text-xs font-medium px-2 py-0.5 rounded-full ${tipoColor(p.tipoPoliza)}">${p.tipoTexto}</span>
        </td>
        <td class="px-3 py-2 font-mono text-sm">${p.folio}</td>
        <td class="px-3 py-2 max-w-md truncate" title="${escapeHtml(p.concepto)}">${escapeHtml(p.concepto)}</td>
        <td class="px-3 py-2 text-right font-mono text-sm">${p.movimientos.length}</td>
        <td class="px-3 py-2 text-right font-mono text-sm">$${formatNum(total)}</td>
        <td class="px-3 py-2 text-xs text-gray-400 font-mono" title="${p.uuid || ''}">${(p.uuid || '').slice(0, 8)}...</td>
      `;
      tbody.appendChild(tr);
    });

    document.querySelectorAll('.poliza-check').forEach(cb => {
      cb.addEventListener('change', actualizarSeleccion);
    });

    actualizarStatusEmpresa();
  } catch (e) {
    document.getElementById('polizasBody').innerHTML = `<tr><td colspan="8" class="text-center py-4 text-red-500">Error: ${escapeHtml(e.message || e)}</td></tr>`;
  }
}

function toggleSelectAll(e) {
  document.querySelectorAll('.poliza-check').forEach(cb => cb.checked = e.target.checked);
  actualizarSeleccion();
}

function actualizarSeleccion() {
  const total = document.querySelectorAll('.poliza-check').length;
  const selected = document.querySelectorAll('.poliza-check:checked').length;
  const badge = document.getElementById('selectedBadge');
  if (selected > 0) {
    badge.textContent = `${selected} seleccionadas`;
    badge.classList.remove('hidden');
  } else {
    badge.classList.add('hidden');
  }
  document.getElementById('btnImportar').disabled = selected === 0;
}

async function importarSeleccionadas() {
  const indices = [];
  document.querySelectorAll('.poliza-check:checked').forEach(cb => {
    indices.push(parseInt(cb.dataset.index));
  });

  if (indices.length === 0) return;

  document.getElementById('stepProgress').classList.remove('hidden');
  document.getElementById('progressContainer').classList.remove('hidden');
  document.getElementById('resultadosContainer').classList.add('hidden');
  document.getElementById('resumenBox').classList.add('hidden');
  document.getElementById('btnImportar').disabled = true;

  const bar = document.getElementById('progressBar');
  const text = document.getElementById('progressText');
  bar.style.width = '0%';
  text.textContent = 'Importando... 0%';

  try {
    const data = await API.post('/api/importacion/importar', {
      ruta: archivoActual,
      indices: indices
    });

    bar.style.width = '100%';
    text.textContent = 'Completado';

    const container = document.getElementById('resultadosContainer');
    const list = document.getElementById('resultadosList');
    container.classList.remove('hidden');
    list.innerHTML = '';

    data.resultados.forEach(r => {
      const div = document.createElement('div');
      div.className = `p-3 rounded-lg text-sm border ${r.exitoso ? 'bg-green-50 border-green-200' : 'bg-red-50 border-red-200'}`;
      div.innerHTML = `
        <div class="flex justify-between items-start">
          <div>
            <span class="font-medium ${r.exitoso ? 'text-green-700' : 'text-red-700'}">${r.exitoso ? '✅' : '❌'} Folio ${r.folio}</span>
            <p class="text-gray-600 text-xs mt-0.5">${escapeHtml(r.concepto.slice(0, 80))}</p>
          </div>
          <span class="text-xs ${r.exitoso ? 'text-green-600' : 'text-red-600'}">${escapeHtml(r.mensaje)}</span>
        </div>
      `;
      list.appendChild(div);
    });

    const resumen = document.getElementById('resumenBox');
    resumen.classList.remove('hidden');
    if (data.errores === 0) {
      resumen.className = 'mt-6 p-4 rounded-lg text-sm bg-green-100 text-green-700';
      resumen.textContent = `Importación completada: ${data.importadas} de ${data.total} pólizas creadas correctamente.`;
    } else {
      resumen.className = 'mt-6 p-4 rounded-lg text-sm bg-yellow-100 text-yellow-700';
      resumen.textContent = `Importación finalizada: ${data.importadas} exitosas, ${data.errores} errores de ${data.total} total.`;
    }
  } catch (e) {
    bar.style.width = '0%';
    text.textContent = 'Error';
    mostrarError(e.message || e);
  }

  document.getElementById('btnImportar').disabled = false;
}

async function actualizarStatusEmpresa() {
  try {
    const data = await API.get('/api/sesion/status');
    const el = document.getElementById('estadoEmpresa');
    if (data.empresaAbierta) {
      el.textContent = `Empresa destino: ${data.empresaAbierta}`;
      el.className = 'text-sm text-green-600 self-center font-medium';
    } else {
      el.textContent = '⚠️ No hay empresa abierta. Abra una empresa en Conexión primero.';
      el.className = 'text-sm text-red-600 self-center font-medium';
      document.getElementById('btnImportar').disabled = true;
    }
  } catch (e) {
    console.error(e);
  }
}

function tipoColor(tipo) {
  switch (tipo) {
    case 1: return 'bg-blue-100 text-blue-700';
    case 2: return 'bg-red-100 text-red-700';
    case 3: return 'bg-purple-100 text-purple-700';
    default: return 'bg-gray-100 text-gray-700';
  }
}

function formatNum(n) {
  return n.toLocaleString('es-MX', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
}

function escapeHtml(s) {
  if (!s) return '';
  const div = document.createElement('div');
  div.textContent = s;
  return div.innerHTML;
}

function mostrarError(msg) {
  const text = typeof msg === 'string' ? msg : msg.message || 'Error desconocido';
  const div = document.createElement('div');
  div.className = 'p-4 rounded-lg text-sm bg-red-100 text-red-700 border border-red-200 mb-4';
  div.textContent = '⚠️ ' + text;
  const main = document.querySelector('main');
  main.insertBefore(div, main.firstChild);
  setTimeout(() => div.remove(), 8000);
}
