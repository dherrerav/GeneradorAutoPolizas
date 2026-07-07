using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SDKCONTPAQNGLib;

namespace Sesion1_Asociacion_Pago
{
    class PagoC
    {
        //objeto Tipo Egreso
        public static TSdkEgreso lSdkEgreso = new TSdkEgreso();


        public static void egresoBancario(int ejercicioPol, int periodoPol, int numPol, int idPol, int totalPoliza)
        {
            //se pasa la sesión
            lSdkEgreso.setSesion(Program.lSdksesion);

            //Se inicializa objeto
            lSdkEgreso.iniciarInfo();

            //Llenar Propiedades egreso
            
            lSdkEgreso.TipoDocumento = "45";
            
            lSdkEgreso.Fecha = DateTime.Today;
            lSdkEgreso.Ejercicio = 2015;
            lSdkEgreso.Periodo = 6;
            lSdkEgreso.FechaAplicacion = DateTime.Today;
            lSdkEgreso.EjercicioAp = 2015;
            lSdkEgreso.PeriodoAp = 6;
            lSdkEgreso.CodigoPersona = "2";
            lSdkEgreso.BeneficiarioPagador = "AAA BBB CC DD";
            lSdkEgreso.IdCuentaCheques = 1;
            lSdkEgreso.TipoCambio = 0;
            lSdkEgreso.Total = totalPoliza;
            lSdkEgreso.Referencia = "Contabilidad";
            lSdkEgreso.Concepto = "Generada desde SDK";
            
            //Campos Requeridos Para la Generación del XML
            lSdkEgreso.CuentaDestino = "12345678";
            lSdkEgreso.MetodoDePago = "03";
            lSdkEgreso.BancoDestino = 14;
            
            //Llenar propiedades ref. Poliza
            lSdkEgreso.EjercicioPol = ejercicioPol;
            lSdkEgreso.PeriodoPol = periodoPol;
            lSdkEgreso.TipoPol = 2;
            lSdkEgreso.NumPol = numPol;
            lSdkEgreso.IdPoliza = idPol;
            lSdkEgreso.Origen = 11;

            lSdkEgreso.PosibilidadPago = 0;
            lSdkEgreso.EsProyectado = 0;

            //Generar El egreso
            Program.lResult = lSdkEgreso.crea();
            if (Program.lResult > 0)
            {
                Console.WriteLine("Egreso Creado");
                Console.ReadLine();
                Program.menu();
                
            }
            else
            {
                Console.WriteLine("Error: " + lSdkEgreso.getMensajeError());
                Console.ReadLine();
                Program.menu();
            }


        }//Fin egresoBancario


    }
}
