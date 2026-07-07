let polizasData = [];
let archivoActual = '';

function mostrarStep(n) {
  document.getElementById('step1').classList.toggle('hidden', n !== 1);
  document.getElementById('step2').classList.toggle('hidden', n !== 2);
  document.getElementById('step3').classList.toggle('hidden', n !== 3);
}

document.addEventListener('DOMContentLoaded', () => {
  cargarEmpresas();
  document.getElementById('cmbEmpresaOrigen').addEventListener('change', cargarArchivos);
  document.getElementById('btnSiguiente1').addEventListener('click', () => previewArchivo(archivoActual));
  document.getElementById('btnAtras2').addEventListener('click', () => mostrarStep(1));
  document.getElementById('btnImportar').addEventListener('click', importarSeleccionadas);
  document.getElementById('checkAll').addEventListener('change', toggleSelectAll);
  document.getElementById('btnFinalizar').addEventListener('click', () => window.location.href = '/');
});

async function cargarEmpresas() {
  try {
    const empresas = await API.get('/api/sesion/empresas');
    const select = document.getElementById('cmbEmpresaOrigen');
    select.innerHTML = '<option value="">Seleccione empresa</option>';
    empresas.forEach(emp => {
      const opt = document.createElement('option');
      opt.value = emp;
      opt.textContent = emp;
      select.appendChild(opt);
    });
  } catch (e) {
    console.error(e);
  }
}

async function cargarArchivos() {
  const empresa = document.getElementById('cmbEmpresaOrigen').value;
  const select = document.getElementById('cmbArchivo');
  select.innerHTML = '<option value="">Cargando...</option>';
  select.disabled = true;
  document.getElementById('btnSiguiente1').disabled = true;

  if (!empresa) {
    select.innerHTML = '<option value="">Seleccione una empresa primero</option>';
    select.disabled = true;
    return;
  }

  try {
    const dir = `C:\\Compac\\Empresas\\${empresa}`;
    const data = await API.get(`/api/importacion/archivos?directorio=${encodeURIComponent(dir)}`);
    select.innerHTML = '';
    if (!data.archivos || data.archivos.length === 0) {
      select.innerHTML = '<option value="">No se encontraron archivos pólizas*.txt</option>';
      select.disabled = true;
      return;
    }
    data.archivos.forEach(a => {
      const opt = document.createElement('option');
      opt.value = a.ruta;
      opt.textContent = `${a.nombre} (${a.tamano > 1048576 ? (a.tamano / 1048576).toFixed(1) + ' MB' : (a.tamano / 1024).toFixed(0) + ' KB'})`;
      select.appendChild(opt);
    });
    select.disabled = false;
    archivoActual = data.archivos[0].ruta;
    select.addEventListener('change', () => { archivoActual = select.value; });
    document.getElementById('btnSiguiente1').disabled = false;
  } catch (e) {
    select.innerHTML = '<option value="">Error al cargar archivos</option>';
    select.disabled = true;
  }
}

async function previewArchivo(ruta) {
  if (!ruta) { mostrarAlert('error', 'Seleccione un archivo'); return; }
  mostrarStep(2);
  document.getElementById('previewBody').innerHTML = '<tr><td colspan="7" class="text-center py-4 text-gray-500">Cargando...</td></tr>';

  try {
    const data = await API.get(`/api/importacion/preview?ruta=${encodeURIComponent(ruta)}`);
    polizasData = data.polizas;
    document.getElementById('lblSeleccion').textContent = `${data.totalPolizas} pólizas encontradas`;

    const tbody = document.getElementById('previewBody');
    tbody.innerHTML = '';

    polizasData.forEach((p, i) => {
      const total = p.totalCargos || 0;
      const tr = document.createElement('tr');
      tr.className = 'border-b border-gray-100 hover:bg-gray-50';
      tr.innerHTML = `
        <td class="px-4 py-3"><input type="checkbox" class="poliza-check w-4 h-4 text-blue-600 rounded" data-index="${i}" checked></td>
        <td class="px-4 py-3 text-gray-900">${i + 1}</td>
        <td class="px-4 py-3 whitespace-nowrap">${p.fecha}</td>
        <td class="px-4 py-3"><span class="text-xs font-medium px-2 py-0.5 rounded-full ${tipoColor(p.tipoPoliza)}">${tipoTexto(p.tipoPoliza)}</span></td>
        <td class="px-4 py-3 font-mono text-sm">${p.folio}</td>
        <td class="px-4 py-3 text-center text-sm">${p.movimientos.length}</td>
        <td class="px-4 py-3 text-right font-mono text-sm">$${formatNum(total)}</td>
      `;
      tbody.appendChild(tr);
    });

    document.querySelectorAll('.poliza-check').forEach(cb => {
      cb.addEventListener('change', actualizarSeleccion);
    });
    actualizarSeleccion();
  } catch (e) {
    document.getElementById('previewBody').innerHTML = `<tr><td colspan="7" class="text-center py-4 text-red-500">Error: ${e.message || e}</td></tr>`;
  }
}

function toggleSelectAll(e) {
  document.querySelectorAll('.poliza-check').forEach(cb => cb.checked = e.target.checked);
  actualizarSeleccion();
}

function actualizarSeleccion() {
  const selected = document.querySelectorAll('.poliza-check:checked').length;
  document.getElementById('btnImportar').disabled = selected === 0;
  document.getElementById('btnImportar').textContent = `Importar ${selected} pólizas`;
}

async function importarSeleccionadas() {
  const indices = [];
  document.querySelectorAll('.poliza-check:checked').forEach(cb => {
    indices.push(parseInt(cb.dataset.index));
  });
  if (indices.length === 0) return;

  mostrarStep(3);
  const bar = document.getElementById('progressBar');
  const text = document.getElementById('progressText');
  const tbody = document.getElementById('resultsBody');
  tbody.innerHTML = '';
  bar.style.width = '0%';
  text.textContent = '0 / ' + indices.length;

  try {
    const data = await API.post('/api/importacion/importar', {
      ruta: archivoActual,
      indices: indices
    });

    bar.style.width = '100%';
    text.textContent = 'Completado';

    data.resultados.forEach(r => {
      const tr = document.createElement('tr');
      tr.className = 'border-b border-gray-100';
      tr.innerHTML = `
        <td class="px-4 py-3">${r.indice + 1}</td>
        <td class="px-4 py-3 font-mono">${r.folio || '-'}</td>
        <td class="px-4 py-3 whitespace-nowrap">${r.fecha || ''}</td>
        <td class="px-4 py-3 text-sm truncate max-w-xs">${r.concepto ? r.concepto.slice(0, 60) : ''}</td>
        <td class="px-4 py-3">
          <span class="text-xs font-medium px-2 py-0.5 rounded-full ${r.exitoso ? 'bg-green-100 text-green-700' : 'bg-red-100 text-red-700'}">
            ${r.exitoso ? '✅ Creada' : '❌ ' + (r.mensaje || 'Error')}
          </span>
        </td>
      `;
      tbody.appendChild(tr);
    });
  } catch (e) {
    text.textContent = 'Error';
    mostrarAlert('error', e.message || e);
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

function tipoTexto(tipo) {
  switch (tipo) {
    case 1: return 'INGRESOS';
    case 2: return 'EGRESOS';
    case 3: return 'DIARIO';
    default: return 'TIPO ' + tipo;
  }
}

function formatNum(n) { return Number(n).toLocaleString('es-MX', { minimumFractionDigits: 2, maximumFractionDigits: 2 }); }

function mostrarAlert(tipo, msg) {
  const box = document.getElementById('alertBox');
  box.className = `p-4 rounded-lg border text-sm ${tipo === 'error' ? 'bg-red-50 text-red-700 border-red-200' : 'bg-green-50 text-green-700 border-green-200'}`;
  box.textContent = msg;
  box.classList.remove('hidden');
}
