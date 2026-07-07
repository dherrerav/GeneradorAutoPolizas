document.addEventListener('DOMContentLoaded', () => {
  const btnConectar = document.getElementById('btnConectar');
  const btnFirmar = document.getElementById('btnFirmar');
  const btnAbrir = document.getElementById('btnAbrir');
  const btnContinuar = document.getElementById('btnContinuar');
  const cmbEmpresas = document.getElementById('cmbEmpresas');
  const resultBox = document.getElementById('resultBox');

  function mostrarResultado(tipo, mensaje) {
    resultBox.className = `p-4 rounded-lg text-sm ${tipo === 'ok' ? 'bg-green-50 text-green-700 border border-green-200' : 'bg-red-50 text-red-700 border border-red-200'}`;
    resultBox.textContent = mensaje;
    resultBox.classList.remove('hidden');
  }

  function actualizarSteps(status) {
    const s1 = document.getElementById('step1Status');
    const s2 = document.getElementById('step2Status');
    const s3 = document.getElementById('step3Status');
    s1.textContent = status.conectado ? '✅ Listo' : 'Pendiente';
    s1.className = `text-sm px-2 py-1 rounded-full ${status.conectado ? 'bg-green-100 text-green-700' : 'bg-gray-100 text-gray-500'}`;
    s2.textContent = status.usuarioIngresado ? '✅ Listo' : 'Pendiente';
    s2.className = `text-sm px-2 py-1 rounded-full ${status.usuarioIngresado ? 'bg-green-100 text-green-700' : 'bg-gray-100 text-gray-500'}`;
    s3.textContent = status.empresaAbierta ? '✅ Listo' : 'Pendiente';
    s3.className = `text-sm px-2 py-1 rounded-full ${status.empresaAbierta ? 'bg-green-100 text-green-700' : 'bg-gray-100 text-gray-500'}`;

    btnFirmar.disabled = !status.conectado;
    cmbEmpresas.disabled = !status.usuarioIngresado;
    btnAbrir.disabled = !status.usuarioIngresado;
    btnContinuar.classList.toggle('hidden', !status.empresaAbierta);
  }

  async function cargarStatus() {
    try {
      const data = await API.get('/api/sesion/status');
      actualizarSteps(data);
    } catch (e) {
      console.error('Error al obtener status:', e);
    }
  }

  btnConectar.addEventListener('click', async () => {
    try {
      btnConectar.disabled = true;
      btnConectar.textContent = 'Conectando...';
      const data = await API.post('/api/sesion/conectar');
      mostrarResultado('ok', data.mensaje);
      await cargarStatus();
    } catch (e) {
      mostrarResultado('error', typeof e === 'string' ? e : 'Error de conexión');
    } finally {
      btnConectar.disabled = false;
      btnConectar.textContent = 'Iniciar Conexión SDK';
    }
  });

  btnFirmar.addEventListener('click', async () => {
    try {
      btnFirmar.disabled = true;
      btnFirmar.textContent = 'Firmando...';
      const data = await API.post('/api/sesion/firmar');
      mostrarResultado('ok', data.mensaje);
      await cargarStatus();
      await cargarEmpresas();
    } catch (e) {
      mostrarResultado('error', typeof e === 'string' ? e : 'Error al firmar');
    } finally {
      btnFirmar.disabled = false;
      btnFirmar.textContent = 'Iniciar Sesión Contpaqi';
    }
  });

  async function cargarEmpresas() {
    try {
      const empresas = await API.get('/api/sesion/empresas');
      cmbEmpresas.innerHTML = '<option value="">Seleccione una empresa</option>';
      empresas.forEach(emp => {
        const opt = document.createElement('option');
        opt.value = emp;
        opt.textContent = emp;
        cmbEmpresas.appendChild(opt);
      });
    } catch (e) {
      console.error('Error al cargar empresas:', e);
    }
  }

  btnAbrir.addEventListener('click', async () => {
    const empresa = cmbEmpresas.value;
    if (!empresa) {
      mostrarResultado('error', 'Seleccione una empresa');
      return;
    }
    try {
      btnAbrir.disabled = true;
      btnAbrir.textContent = 'Abriendo...';
      const data = await API.post('/api/sesion/abrir', { empresa });
      mostrarResultado('ok', data.mensaje);
      await cargarStatus();
    } catch (e) {
      mostrarResultado('error', typeof e === 'string' ? e : 'Error al abrir empresa');
    } finally {
      btnAbrir.disabled = false;
      btnAbrir.textContent = 'Abrir Empresa';
    }
  });

  btnContinuar.addEventListener('click', () => {
    window.location.href = '/';
  });

  cargarStatus();
});
