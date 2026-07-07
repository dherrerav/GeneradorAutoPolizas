using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SDKCONTPAQNGLib;

namespace Sesion1_Asociacion_Pago
{
    class Program
    {
        public static int lResult = 0;          //Variable Manejo Errores
        static string empresa = string.Empty;   //Variable para guardar nombreEmpresa
        public static TSdkSesion lSdksesion = new TSdkSesion(); //Variable TSDKSESION
        

        static void Main(string[] args)
        {
            menu(); //Llamar Menú
        }
                
 
         public static void menu()
        {
            Console.Clear();
            Console.WriteLine("\t-------------- Sesión 1 -------------|");
            Console.WriteLine("\t|   1.- Iniciar Sesion/Abrir Empresa |");
            Console.WriteLine("\t|   2.- Póliza/pago                  |");
            Console.WriteLine("\t|   3.- Cerrar empresa               |");
            Console.WriteLine("\t|   4.- Salir aplicación             |");
            Console.WriteLine("\t-------------------------------------|");
            Console.Write("Seleccione una Opción: ");
            string opc = Console.ReadLine();
                 
           switch (opc)
            {
                case "1":
                    inicio_sesion();
                    break;
                case "2":
                   //se verifica que la conexión este Activa y el ingreso del usuario sea != 0
                    if (lSdksesion.conexionActiva == 1 && lSdksesion.ingresoUsuario == 0)
                    {
                        Console.WriteLine("Verificque Inicio de Sesión/Ingreso Usuario");
                    }
                    else
                    {
                        //Se llama el método para crear la póliza
                        PolizaC.crearEncabezadoPoliza();
                    }
                    
                    break;
                case "3":
                    cerrar_empresa();
                    break;
                case "4":
                    finaliza_sdk();
                    break;              
                default:
                    Console.WriteLine("Opción no Válida");
                    Console.ReadLine();
                    menu();
                    break;
            }

        }
                           
         private static void inicio_sesion()
        {
             //Verificar la conexión con el SDK
            if (lSdksesion.conexionActiva == 0)
            {
                lSdksesion.iniciaConexion();
            }
            if (lSdksesion.conexionActiva == 1 && lSdksesion.ingresoUsuario == 0)
            {
                lSdksesion.firmaUsuario();
            }
            if (lSdksesion.conexionActiva == 1 && lSdksesion.ingresoUsuario == 1)
            {
                 abre_Empresa();
            }
        }
                 
         private static void abre_Empresa()
        {
             //Variable que guarda el nombre de la empresa
            empresa = "ctLa_Casa_Azul_SA_de_CV";

          lResult = lSdksesion.abreEmpresa(empresa); //Método para abrir la empresa
              if (lResult == 0)
              {
                  Console.WriteLine("Error: " + lSdksesion.UltimoMsjError);
                  Console.ReadLine();
                  menu();
              }
              else
              {
                Console.WriteLine("Abrio correctamente Empresa: " + empresa);
                Console.ReadLine();
                menu();
              }
            
        }
                 
         private static void cerrar_empresa()
       {
             //Método Para cerrar empresa
           lSdksesion.cierraEmpresa();
           Console.WriteLine("Se Cerro Empresa");
           Console.ReadLine();
           menu();
       }

                
         private static void finaliza_sdk()
       {
             //Método Finalizar Conexión SDK
           lSdksesion.finalizaConexion();
           Console.WriteLine("Se finalizó SDK");
           Console.ReadLine();
       }
       
        

    }//Fin clase principal




}
