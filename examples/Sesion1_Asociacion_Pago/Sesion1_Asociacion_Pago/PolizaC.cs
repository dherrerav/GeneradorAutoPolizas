using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SDKCONTPAQNGLib;

namespace Sesion1_Asociacion_Pago
{
    class PolizaC
    {
        static int lResult = 0; //Manejo de Errores
        static TSdkPoliza lSdkPoliza = new TSdkPoliza(); //Objeto tipo Póliza
        static TSdkMovimientoPoliza lSdkMovto = new TSdkMovimientoPoliza(); //Objeto Movto Póliza
              

        public static void crearEncabezadoPoliza()
        {
            Console.Clear();
            //pasar Sesión iniciada
            lSdkPoliza.setSesion(Program.lSdksesion);
            
            //inicializar Objeto
            lSdkPoliza.iniciarInfo();

            //llenar Propiedades objeto
            lSdkPoliza.Tipo = ETIPOPOLIZA.TIPO_EGRESOS;
            lSdkPoliza.Clase = ECLASEPOLIZA.CLASE_AFECTAR;
            lSdkPoliza.Impresa = 0;
            lSdkPoliza.Fecha = DateTime.Today;
            lSdkPoliza.SistOrigen = ESISTORIGEN.ORIG_CONTPAQNG;
            lSdkPoliza.Ajuste = 0;
            lSdkPoliza.Concepto = "SDK_CONTA";
           
            Console.WriteLine("Termino carga encabezado Póliza");
            Console.ReadLine();

            //Crear encabezado de Póliza
            crearMovtoPoliza();


        }//Crear Póliza

        public static void crearMovtoPoliza()
        {
//------------- Cargo ----------------------------------------------
            //Pasar sesiónn al objeto
            lSdkMovto.setSesion(Program.lSdksesion);
            
            //Incializar objeto
            lSdkMovto.iniciarInfo();
            
            //Llenar Propiedades
            lSdkMovto.NumMovto = 1;
            lSdkMovto.CodigoCuenta = "5010800";
            lSdkMovto.TipoMovto = ETIPOIMPORTEMOVPOLIZA.MOVPOLIZA_CARGO;
            lSdkMovto.Importe = 100;
            lSdkMovto.ImporteME = 0;
            lSdkMovto.Diario = 0;
            lSdkMovto.SegmentoNegocio = "0";

            //Agregar movimientos al objeto Póliza CARGO
            lResult = lSdkPoliza.agregaMovimiento(lSdkMovto);
            if (lResult > 0)
            {
                Console.WriteLine("Primer Movimiento");
                Console.ReadLine();
            }
            else
            {
               Console.WriteLine("Error: " + lSdkPoliza.getMensajeError());
               Console.ReadLine();
            }

//--------------- Abono ------------------------------------------
            //Inicializar objeto (Borrado Información)
            lSdkMovto.iniciarInfo();
            
            //Llenar Propiedades
            lSdkMovto.NumMovto = 2;
            lSdkMovto.CodigoCuenta = "1020001";
            lSdkMovto.TipoMovto = ETIPOIMPORTEMOVPOLIZA.MOVPOLIZA_ABONO;
            lSdkMovto.Importe = 100;
            lSdkMovto.ImporteME = 0;
            lSdkMovto.Diario = 0;
            lSdkMovto.SegmentoNegocio = "0";

            
            lResult = lSdkPoliza.agregaMovimiento(lSdkMovto);
            if (lResult > 0)
            {
                Console.WriteLine("Segundo Movimiento");
                Console.ReadLine();
                PolizaC.crearPoliza(); //Llamar metodo para crear la Poliza con sus Movtos
            }
            else
            {
                Console.WriteLine("Error: " + lSdkPoliza.getMensajeError());
                Console.ReadLine();
            }
            
            

        }//Fin Crear MovtoPoliza

        public static void crearPoliza()
        {
           int idPol;
           decimal Cargo;
                       
            //Crear Póliza
           lResult = lSdkPoliza.crea();
           if (lResult > 0)
           {
               Console.WriteLine("||| Se Registro la Póliza |||");
               Console.ReadLine();
               Console.Clear();
               Console.Write("Generar Pago de la Póliza (Presione Enter) >>>> ");
               Console.ReadLine();

//----------- NUevo Objeto Póliza para Buscar ------------------------------------
              
              TSdkPoliza pol = new TSdkPoliza();
              pol.setSesion(Program.lSdksesion);
              pol.iniciarInfo();
              
               //Busqueda del ultimo Número
             
              int numero = pol.getUltimoNumero(2015, 5, ETIPOPOLIZA.TIPO_EGRESOS);
              
              numero = numero - 1;

              lResult = pol.buscaPorLlavePrimaria(2015, 6, ETIPOPOLIZA.TIPO_EGRESOS, numero);
              if (lResult > 0)
              {
                  idPol = pol.Id;
                 
                  Cargo = pol.Cargos;
                  

                  //Método para Generar el Egreso Bancario
                  //Ejercicio, Periodo, # POl, Id Pol
                  PagoC.egresoBancario(2015, 6, numero, idPol, Convert.ToInt32(Cargo));
                  //Error La póliza debe Existir
              }
                            

           }
           else
           {
               Console.WriteLine("Error: " + lSdkPoliza.getMensajeError());
               Console.ReadLine();
               Program.menu();
           }
        }



    }//Fin Clase PolizaC
}
