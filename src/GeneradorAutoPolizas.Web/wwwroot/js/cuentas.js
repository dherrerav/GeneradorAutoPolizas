const MAPEO_DEFAULT = {
  cuentas: {
    INGRESOS: { cargo: '11010100', abonoIngresos: '41011010', abonoIVA: '21040800' },
    EGRESOS: { cargoGastos: '53020600', cargoIVA: '12040100', abono: '21029811' },
    PAGO: { cargoBancos: '11020100', abonoClientes: '12010000', abonoIVAPorPagar: '21040100', cargoIVAAcreditable: '12040100' },
    DIARIO: { cargo: '11010100', abono: '21029811' }
  }
};

const SIMPLE_IDS = ['cuentaBancos','cuentaClientes','cuentaIngresos','cuentaGastos','cuentaProveedores','cuentaIvaAcreditable','cuentaIvaPorPagar'];

function simpleToNested(values) {
  return {
    cuentas: {
      INGRESOS: { cargo: values.cuentaBancos, abonoIngresos: values.cuentaIngresos, abonoIVA: values.cuentaIvaPorPagar },
      EGRESOS: { cargoGastos: values.cuentaGastos, cargoIVA: values.cuentaIvaAcreditable, abono: values.cuentaProveedores },
      PAGO: { cargoBancos: values.cuentaBancos, abonoClientes: values.cuentaClientes, abonoIVAPorPagar: values.cuentaIvaPorPagar, cargoIVAAcreditable: values.cuentaIvaAcreditable },
      DIARIO: { cargo: values.cuentaBancos, abono: values.cuentaProveedores }
    }
  };
}

document.addEventListener('DOMContentLoaded', () => {
  cargarConfig();
  document.getElementById('btnGuardar').addEventListener('click', guardarConfig);
  document.getElementById('btnRestaurar').addEventListener('click', restaurarDefault);
});

async function cargarConfig() {
  let config = MAPEO_DEFAULT;
  try {
    const data = await API.get('/api/cuentas/mapeo');
    if (data && data.cuentas) config = data;
  } catch { }

  const c = config.cuentas;
  document.getElementById('cuentaBancos').value = c.INGRESOS?.cargo || '';
  document.getElementById('cuentaClientes').value = c.PAGO?.abonoClientes || '';
  document.getElementById('cuentaIngresos').value = c.INGRESOS?.abonoIngresos || '';
  document.getElementById('cuentaGastos').value = c.EGRESOS?.cargoGastos || '';
  document.getElementById('cuentaProveedores').value = c.EGRESOS?.abono || '';
  document.getElementById('cuentaIvaAcreditable').value = c.EGRESOS?.cargoIVA || '';
  document.getElementById('cuentaIvaPorPagar').value = c.INGRESOS?.abonoIVA || '';
}

async function guardarConfig() {
  const values = {};
  SIMPLE_IDS.forEach(id => { values[id] = document.getElementById(id).value; });
  const config = simpleToNested(values);

  try {
    const res = await API.put('/api/cuentas/mapeo', config);
    mostrarResultado('ok', res.mensaje || 'Configuración guardada');
  } catch (e) {
    mostrarResultado('error', typeof e === 'string' ? e : 'Error al guardar');
  }
}

function restaurarDefault() {
  const d = MAPEO_DEFAULT.cuentas;
  document.getElementById('cuentaBancos').value = d.INGRESOS.cargo;
  document.getElementById('cuentaClientes').value = d.PAGO.abonoClientes;
  document.getElementById('cuentaIngresos').value = d.INGRESOS.abonoIngresos;
  document.getElementById('cuentaGastos').value = d.EGRESOS.cargoGastos;
  document.getElementById('cuentaGastos').value = d.EGRESOS.cargoGastos;
  document.getElementById('cuentaProveedores').value = d.EGRESOS.abono;
  document.getElementById('cuentaIvaAcreditable').value = d.EGRESOS.cargoIVA;
  document.getElementById('cuentaIvaPorPagar').value = d.INGRESOS.abonoIVA;
  mostrarResultado('ok', 'Valores restaurados a default (sin guardar)');
}

function mostrarResultado(tipo, msg) {
  const box = document.getElementById('alertBox');
  box.className = `p-4 rounded-lg border text-sm ${tipo === 'ok' ? 'bg-green-50 text-green-700 border-green-200' : 'bg-red-50 text-red-700 border-red-200'}`;
  box.textContent = msg;
  box.classList.remove('hidden');
  setTimeout(() => box.classList.add('hidden'), 3000);
}
