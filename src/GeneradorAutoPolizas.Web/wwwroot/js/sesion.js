document.addEventListener('DOMContentLoaded', () => {
  const btnConectar = document.getElementById('btnConectar');
  const btnFirmar = document.getElementById('btnFirmar');
  const btnVerificarFirma = document.getElementById('btnVerificarFirma');
  const btnAbrir = document.getElementById('btnAbrir');
  const btnContinuar = document.getElementById('btnContinuar');
  const cmbEmpresas = document.getElementById('cmbEmpresas');
  const resultBox = document.getElementById('resultBox');
  const stepBadge = [1,2,3].map(i => document.getElementById(`step${i}Badge`));
  const stepLabel = [1,2,3].map(i => document.getElementById(`step${i}Label`));

  function mostrarResultado(tipo, mensaje) {
    const colors = { ok: 'bg-green-50 text-green-700 border-green-200', error: 'bg-red-50 text-red-700 border-red-200', info: 'bg-blue-50 text-blue-700 border-blue-200' };
    resultBox.className = `p-4 rounded-lg border text-sm ${colors[tipo] || colors.info}`;
    resultBox.textContent = mensaje;
    resultBox.classList.remove('hidden');
  }

  function actualizarSteps(status) {
    const done = (n, ok) => {
      stepBadge[n-1].className = `flex items-center justify-center w-8 h-8 mx-auto mb-2 rounded-full text-white text-xs font-bold ${ok ? 'bg-green-500' : 'bg-gray-100 text-gray-500'}`;
      stepBadge[n-1].textContent = ok ? '✓' : n;
      stepLabel[n-1].className = ok ? 'text-green-600 font-medium' : 'text-gray-500';
    };
    done(1, status.conectado);
    done(2, status.usuarioIngresado);
    done(3, !!status.empresaAbierta);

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
      btnFirmar.textContent = 'Solicitando...';
      const data = await API.post('/api/sesion/firmar');
      mostrarResultado('info', data.mensaje || 'Revise su escritorio de Windows');
      btnFirmar.textContent = 'Iniciar Sesión (reenviar)';
      btnVerificarFirma.classList.remove('hidden');
      await cargarStatus();
      await cargarEmpresas();
    } catch (e) {
      mostrarResultado('error', typeof e === 'string' ? e : 'Error al firmar');
    } finally {
      btnFirmar.disabled = false;
    }
  });

  if (btnVerificarFirma) {
    btnVerificarFirma.addEventListener('click', async () => {
      await cargarStatus();
      await cargarEmpresas();
      mostrarResultado('info', 'Estado actualizado');
    });
  }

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
