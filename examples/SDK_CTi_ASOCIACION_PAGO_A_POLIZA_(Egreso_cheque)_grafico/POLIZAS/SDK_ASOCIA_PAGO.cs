using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SDKCONTPAQNGLib;
using System.Windows.Forms;

namespace POLIZAS
{
    class SDK_ASOCIA_PAGO
    {
        static TSdkPoliza lSdkPoliza = new TSdkPoliza();
        static TSdkMovimientoPoliza lSdkMovto = new TSdkMovimientoPoliza();
        static TSdkEgreso lsdkEgreso = new TSdkEgreso();
        static int lResult;


        public static void asocia()
        {
            #region SetSesion Poliza y Movto
            //pasamos sesion a los objetos de Poliza y Movimiento
            lSdkPoliza.setSesion(SDK.lSdkSesion);
            lSdkMovto.setSesion(SDK.lSdkSesion);
            lsdkEgreso.setSesion(SDK.lSdkSesion);

            #endregion

            #region Inicializar Poliza
            // iniciamos carga
            lSdkPoliza.iniciarInfo();

            //Llenamos las Propiedades del objeto
            lSdkPoliza.Tipo = ETIPOPOLIZA.TIPO_EGRESOS;
            lSdkPoliza.Clase = ECLASEPOLIZA.CLASE_AFECTAR;
            lSdkPoliza.Impresa = 0;
            lSdkPoliza.Fecha = DateTime.Today;
            lSdkPoliza.Diario = 0;
            lSdkPoliza.SistOrigen = ESISTORIGEN.ORIG_CONTPAQNG;
            lSdkPoliza.Ajuste = 0;
            lSdkPoliza.Concepto = "SDK_CONTA";
            
            MessageBox.Show("Termino Carga Poliza EGRESO");
            #endregion

            #region Cargo&Abono movimientos
            //--- Propiedades Movimiento Cargo ----------------------------      

            //Iniciamos Carga
            lSdkMovto.iniciarInfo();

            //Propiedades Movimiento CARGO
            lSdkMovto.NumMovto = 1;
            lSdkMovto.CodigoCuenta = "1020001";
            lSdkMovto.TipoMovto = ETIPOIMPORTEMOVPOLIZA.MOVPOLIZA_CARGO;
            lSdkMovto.Importe = 100;
            lSdkMovto.ImporteME = 0;
            lSdkMovto.Diario = 0;
            lSdkMovto.SegmentoNegocio = "0";


            lResult = lSdkPoliza.agregaMovimiento(lSdkMovto);//Cargamos el Movimiento
            if (lResult > 0)
            {
                MessageBox.Show("Movtos: " + lResult);
            }
            else
            {
                MessageBox.Show("Error: " + lResult);
            }
            
            //--- Propiedades Movimiento Abono ----------------------------
            
            //Iniciamos Carga
            lSdkMovto.iniciarInfo();

            //Propiedades Movimiento Abono
            lSdkMovto.NumMovto = 2;
            lSdkMovto.CodigoCuenta = "5010800";
            lSdkMovto.TipoMovto = ETIPOIMPORTEMOVPOLIZA.MOVPOLIZA_ABONO;
            lSdkMovto.Importe = 100;
            lSdkMovto.ImporteME = 0;
            lSdkMovto.Diario = 0;
            lSdkMovto.SegmentoNegocio = "0";


            lResult = lSdkPoliza.agregaMovimiento(lSdkMovto); //Cargamos el Movimiento
            if (lResult > 0)
            {
                MessageBox.Show("Movtos: " + lResult);
            }
            else
            {
                MessageBox.Show("Error: " + lResult);
            }

            #endregion

            #region Crear Poliza

           lResult = lSdkPoliza.crea();
      

            if (lResult == 0)
            {
                MessageBox.Show(lSdkPoliza.getMensajeError());
            }
            else
            {
                MessageBox.Show("Poliza Creada");
            }


            #endregion

            #region Crear Egreso bancario

            lsdkEgreso.iniciarInfo();

            lsdkEgreso.TipoDocumento = "45"; //tipo de docto Egreso bancario
                                   
                        
            lsdkEgreso.Fecha = DateTime.Today; //Fecha de emisión del documento.
            lsdkEgreso.Ejercicio = 2015; //Ejercicio del documento bancario con base en su emisión.
            lsdkEgreso.Periodo = 2; //Periodo del documento bancario con base en su emisión.
            lsdkEgreso.FechaAplicacion = DateTime.Today; //Fecha de aplicación del documento.
            lsdkEgreso.EjercicioAp = 2015; //Ejercicio de aplicación
            lsdkEgreso.PeriodoAp = 2; //Periodo del documento bancario con base en su aplicación.
            lsdkEgreso.CodigoPersona = "1"; //Código Beneficiario/Pagador
            lsdkEgreso.BeneficiarioPagador = "Agustin Flores"; //Nombre del Beneficiario/Pagor
            lsdkEgreso.IdCuentaCheques = 1; //Identificador de la cuenta bancaria.
            lsdkEgreso.CodigoMonedaTipoCambio = "2";
            lsdkEgreso.TipoCambio = 0;
            lsdkEgreso.Total = 100; //Importe total aplicado al documento bancario
            lsdkEgreso.Referencia = "Contabilidad";


            DateTime fechaPol = lSdkPoliza.Fecha;
             int ejecrcicioPol = int.Parse(fechaPol.Year.ToString());

             int munero = lSdkPoliza.getUltimoNumero(ejecrcicioPol,2,ETIPOPOLIZA.TIPO_EGRESOS);

             //Campos Requeridos Para la Emisión de Pólizas
             lsdkEgreso.CuentaDestino = "12345678"; //Cuenta destino del receptor del pago.
             lsdkEgreso.MetodoDePago = "03"; //Metodo Pago (Transferencia)
             lsdkEgreso.BancoDestino = 14;  //Banco destino del receptor del pago.
            
            lsdkEgreso.EjercicioPol = 2015; //Ejercicio de la póliza.
            lsdkEgreso.PeriodoPol = lSdkPoliza.Periodo; //Periodo de la póliza.
            lsdkEgreso.TipoPol = 2;// este campo comprende el tipo de poliza - Egresos -
            lsdkEgreso.NumPol = munero -1;//este campo es variable corresponde al folio de la poliza
            lsdkEgreso.IdPoliza = lSdkPoliza.Id; //Identificador de la póliza asignada al documento.
            lsdkEgreso.Origen = 11; // sistema origen 11 = CONTPAQ i® CONTABILIDAD 201 = CONTPAQ i® BANCOS



            lsdkEgreso.CodigoMonedaTipoCambio = "2"; //Código de la moneda usada por el tipo de cambio del documento.
            lsdkEgreso.TipoCambio = 13;//Tipo de cambio asignado al documento bancario.
            lsdkEgreso.PosibilidadPago = 0;
            /* Indica la posibilidad de pago del documento:
             * 0 = Alta
             * 1 = Media
             * 2 = Baja */

            lsdkEgreso.EsProyectado = 0; 
            /* Indica si el documento es proyectado:
                True = Proyectado (no afecta saldos).
                False = Real (afecta saldos). */




            lResult = lsdkEgreso.crea();
            if (lResult > 0)
            {
                MessageBox.Show("SE CREO EGRESO " + lResult);
            }
            else
            {
                MessageBox.Show(lsdkEgreso.getMensajeError());
            }
            #endregion


        }

    }
}
