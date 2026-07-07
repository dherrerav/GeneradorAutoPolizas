document.addEventListener('DOMContentLoaded', () => {
  const dropZone = document.getElementById('dropZone');
  const fileInput = document.getElementById('fileInput');
  const btnSeleccionar = document.getElementById('btnSeleccionar');
  const filesList = document.getElementById('filesList');
  const errorBox = document.getElementById('errorBox');
  const continueArea = document.getElementById('continueArea');
  const btnContinuar = document.getElementById('btnContinuar');
  const batchMode = new URLSearchParams(window.location.search).has('batch');

  document.getElementById('batchMode').value = batchMode ? '1' : '0';

  let archivos = [];

  // Drag & drop
  dropZone.addEventListener('dragover', (e) => {
    e.preventDefault();
    dropZone.className = 'border-2 border-dashed border-blue-400 rounded-xl p-10 text-center bg-blue-50';
  });
  dropZone.addEventListener('dragleave', () => {
    dropZone.className = 'border-2 border-dashed border-gray-300 rounded-xl p-10 text-center hover:border-blue-400 cursor-pointer transition-colors bg-white';
  });
  dropZone.addEventListener('drop', (e) => {
    e.preventDefault();
    dropZone.className = 'border-2 border-dashed border-gray-300 rounded-xl p-10 text-center hover:border-blue-400 cursor-pointer transition-colors bg-white';
    procesarArchivos(Array.from(e.dataTransfer.files));
  });

  btnSeleccionar.addEventListener('click', () => fileInput.click());
  fileInput.addEventListener('change', () => procesarArchivos(Array.from(fileInput.files)));

  function mostrarError(msg) {
    errorBox.textContent = msg;
    errorBox.classList.remove('hidden');
  }

  function ocultarError() {
    errorBox.classList.add('hidden');
  }

  async function procesarArchivos(files) {
    ocultarError();
    const xmlFiles = files.filter(f => f.name.endsWith('.xml'));

    if (xmlFiles.length === 0) {
      mostrarError('Solo se aceptan archivos XML');
      return;
    }

    if (!batchMode && xmlFiles.length > 1) {
      mostrarError('Modo individual: solo puedes seleccionar un XML. Usa "Crear varias pólizas" para múltiples.');
      return;
    }

    archivos = xmlFiles;
    renderizarLista();

    // Parse each file
    for (const file of xmlFiles) {
      const item = document.querySelector(`[data-file="${file.name}"]`);
      if (item) item.querySelector('.status').textContent = 'Parseando...';

      try {
        const cfdi = await API.upload('/api/cfdi/parsear', file);
        const item = document.querySelector(`[data-file="${file.name}"]`);
        if (item) {
          item.querySelector('.status').textContent = '✅ Listo';
          item.dataset.cfdi = JSON.stringify(cfdi);
          const tipo = determinarTipoPoliza(cfdi.tipoDeComprobante);
          item.querySelector('.tipo').textContent = tipo;
          item.querySelector('.total').textContent = `$${Number(cfdi.total).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`;
        }
      } catch (e) {
        const item = document.querySelector(`[data-file="${file.name}"]`);
        if (item) {
          item.querySelector('.status').textContent = '❌ Error';
          item.querySelector('.status').className = 'status text-sm text-red-600';
        }
        mostrarError(`Error al parsear ${file.name}: ${typeof e === 'string' ? e : 'Error de servidor'}`);
      }
    }

    checkAllParsed();
  }

  function renderizarLista() {
    filesList.innerHTML = '';
    filesList.classList.remove('hidden');
    continueArea.classList.add('hidden');

    archivos.forEach(f => {
      const div = document.createElement('div');
      div.className = 'flex items-center justify-between p-4';
      div.dataset.file = f.name;
      div.innerHTML = `
        <div class="flex-1">
          <p class="font-medium text-gray-900 text-sm">${f.name}</p>
          <p class="text-xs text-gray-500">${(f.size / 1024).toFixed(1)} KB</p>
        </div>
        <div class="flex items-center gap-4 text-sm">
          <span class="tipo text-gray-400">---</span>
          <span class="total text-gray-400">---</span>
          <span class="status text-sm text-gray-400">Pendiente</span>
        </div>
      `;
      filesList.appendChild(div);
    });
  }

  function checkAllParsed() {
    const items = filesList.querySelectorAll('[data-cfdi]');
    if (items.length === archivos.length && archivos.length > 0) {
      continueArea.classList.remove('hidden');
    }
  }

  btnContinuar.addEventListener('click', () => {
    const items = filesList.querySelectorAll('[data-cfdi]');
    const cfdis = Array.from(items).map(el => JSON.parse(el.dataset.cfdi));
    sessionStorage.setItem('cfdis', JSON.stringify(cfdis));
    window.location.href = '/pages/tipo-poliza.html';
  });
});

function determinarTipoPoliza(tipoCfdi) {
  switch (tipoCfdi) {
    case 'I': return 'INGRESOS';
    case 'E': return 'EGRESOS';
    case 'P': return 'DIARIO';
    case 'N': return 'DIARIO';
    case 'T': return 'DIARIO';
    default: return 'DIARIO';
  }
}
