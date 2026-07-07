const MAPEO_IDS = {
  'INGRESOS': { cargo: 'ingresos-cargo', abonoIngresos: 'ingresos-abono', abonoIVA: 'ingresos-iva' },
  'EGRESOS': { cargoGastos: 'egresos-cargo', cargoIVA: 'egresos-iva', abono: 'egresos-abono' },
  'PAGO': { cargoBancos: 'pago-cargo', abonoClientes: 'pago-abono', abonoIVAPorPagar: 'pago-iva-pagar', cargoIVAAcreditable: 'pago-iva-acred' }
};

const MAPEO_DEFAULT = {
  cuentas: {
    INGRESOS: { cargo: '1000001', abonoIngresos: '4010001', abonoIVA: '2090001' },
    EGRESOS: { cargoGastos: '6010001', cargoIVA: '1190001', abono: '2100001' },
    PAGO: { cargoBancos: '1020001', abonoClientes: '1050001', abonoIVAPorPagar: '2090001', cargoIVAAcreditable: '1190001' },
    DIARIO: { cargo: '1000001', abono: '2100001' }
  },
  descripciones: {
    '1000001': 'CAJA', '1020001': 'BANCOS', '1050001': 'CLIENTES',
    '1190001': 'IVA ACREDITABLE', '2090001': 'IVA POR PAGAR',
    '2100001': 'PROVEEDORES', '4010001': 'INGRESOS POR VENTAS',
    '6010001': 'GASTOS DE OPERACIÓN'
  }
};

document.addEventListener('DOMContentLoaded', () => {
  document.getElementById('loading').classList.add('hidden');
  document.getElementById('content').classList.remove('hidden');

  cargarConfig();

  document.getElementById('btnGuardar').addEventListener('click', guardarConfig);
  document.getElementById('btnRestaurar').addEventListener('click', restaurarDefault);
});

async function cargarConfig() {
  try {
    let config = MAPEO_DEFAULT;
    try {
      const data = await API.get('/api/cuentas/mapeo');
      if (data && data.cuentas) config = data;
    } catch { }

    // Fill INGRESOS
    document.getElementById(MAPEO_IDS.INGRESOS.cargo).value = config.cuentas.INGRESOS?.cargo || '';
    document.getElementById(MAPEO_IDS.INGRESOS.abonoIngresos).value = config.cuentas.INGRESOS?.abonoIngresos || '';
    document.getElementById(MAPEO_IDS.INGRESOS.abonoIVA).value = config.cuentas.INGRESOS?.abonoIVA || '';

    // Fill EGRESOS
    document.getElementById(MAPEO_IDS.EGRESOS.cargoGastos).value = config.cuentas.EGRESOS?.cargoGastos || '';
    document.getElementById(MAPEO_IDS.EGRESOS.cargoIVA).value = config.cuentas.EGRESOS?.cargoIVA || '';
    document.getElementById(MAPEO_IDS.EGRESOS.abono).value = config.cuentas.EGRESOS?.abono || '';

    // Fill PAGO
    document.getElementById(MAPEO_IDS.PAGO.cargoBancos).value = config.cuentas.PAGO?.cargoBancos || '';
    document.getElementById(MAPEO_IDS.PAGO.abonoClientes).value = config.cuentas.PAGO?.abonoClientes || '';
    document.getElementById(MAPEO_IDS.PAGO.abonoIVAPorPagar).value = config.cuentas.PAGO?.abonoIVAPorPagar || '';
    document.getElementById(MAPEO_IDS.PAGO.cargoIVAAcreditable).value = config.cuentas.PAGO?.cargoIVAAcreditable || '';

    // Fill descripciones
    const container = document.getElementById('descripcionesContainer');
    container.innerHTML = '';
    for (const [codigo, desc] of Object.entries(config.descripciones || {})) {
      const div = document.createElement('div');
      div.innerHTML = `
        <label class="block text-sm font-medium text-gray-700 mb-1">${codigo}</label>
        <input type="text" data-codigo="${codigo}" value="${desc}" class="desc-input bg-gray-50 border border-gray-300 text-gray-900 text-sm rounded-lg block w-full p-2.5">
      `;
      container.appendChild(div);
    }
  } catch (e) {
    mostrarResultado('error', 'Error al cargar configuración');
  }
}

async function guardarConfig() {
  const config = {
    cuentas: {
      INGRESOS: {
        cargo: document.getElementById(MAPEO_IDS.INGRESOS.cargo).value,
        abonoIngresos: document.getElementById(MAPEO_IDS.INGRESOS.abonoIngresos).value,
        abonoIVA: document.getElementById(MAPEO_IDS.INGRESOS.abonoIVA).value
      },
      EGRESOS: {
        cargoGastos: document.getElementById(MAPEO_IDS.EGRESOS.cargoGastos).value,
        cargoIVA: document.getElementById(MAPEO_IDS.EGRESOS.cargoIVA).value,
        abono: document.getElementById(MAPEO_IDS.EGRESOS.abono).value
      },
      PAGO: {
        cargoBancos: document.getElementById(MAPEO_IDS.PAGO.cargoBancos).value,
        abonoClientes: document.getElementById(MAPEO_IDS.PAGO.abonoClientes).value,
        abonoIVAPorPagar: document.getElementById(MAPEO_IDS.PAGO.abonoIVAPorPagar).value,
        cargoIVAAcreditable: document.getElementById(MAPEO_IDS.PAGO.cargoIVAAcreditable).value
      },
      DIARIO: { cargo: '1000001', abono: '2100001' }
    },
    descripciones: {}
  };

  document.querySelectorAll('.desc-input').forEach(input => {
    config.descripciones[input.dataset.codigo] = input.value;
  });

  try {
    const res = await API.put('/api/cuentas/mapeo', config);
    mostrarResultado('ok', res.mensaje || 'Configuración guardada');
  } catch (e) {
    mostrarResultado('error', typeof e === 'string' ? e : 'Error al guardar');
  }
}

function restaurarDefault() {
  // INGRESOS
  document.getElementById(MAPEO_IDS.INGRESOS.cargo).value = MAPEO_DEFAULT.cuentas.INGRESOS.cargo;
  document.getElementById(MAPEO_IDS.INGRESOS.abonoIngresos).value = MAPEO_DEFAULT.cuentas.INGRESOS.abonoIngresos;
  document.getElementById(MAPEO_IDS.INGRESOS.abonoIVA).value = MAPEO_DEFAULT.cuentas.INGRESOS.abonoIVA;

  // EGRESOS
  document.getElementById(MAPEO_IDS.EGRESOS.cargoGastos).value = MAPEO_DEFAULT.cuentas.EGRESOS.cargoGastos;
  document.getElementById(MAPEO_IDS.EGRESOS.cargoIVA).value = MAPEO_DEFAULT.cuentas.EGRESOS.cargoIVA;
  document.getElementById(MAPEO_IDS.EGRESOS.abono).value = MAPEO_DEFAULT.cuentas.EGRESOS.abono;

  // PAGO
  document.getElementById(MAPEO_IDS.PAGO.cargoBancos).value = MAPEO_DEFAULT.cuentas.PAGO.cargoBancos;
  document.getElementById(MAPEO_IDS.PAGO.abonoClientes).value = MAPEO_DEFAULT.cuentas.PAGO.abonoClientes;
  document.getElementById(MAPEO_IDS.PAGO.abonoIVAPorPagar).value = MAPEO_DEFAULT.cuentas.PAGO.abonoIVAPorPagar;
  document.getElementById(MAPEO_IDS.PAGO.cargoIVAAcreditable).value = MAPEO_DEFAULT.cuentas.PAGO.cargoIVAAcreditable;

  // Descripciones
  document.querySelectorAll('.desc-input').forEach(input => {
    input.value = MAPEO_DEFAULT.descripciones[input.dataset.codigo] || '';
  });

  mostrarResultado('ok', 'Valores restaurados a default (sin guardar)');
}

function mostrarResultado(tipo, msg) {
  const box = document.getElementById('resultBox');
  box.className = `p-4 rounded-lg text-sm ${tipo === 'ok' ? 'bg-green-50 text-green-700 border border-green-200' : 'bg-red-50 text-red-700 border border-red-200'}`;
  box.textContent = msg;
  box.classList.remove('hidden');
  setTimeout(() => box.classList.add('hidden'), 3000);
}
