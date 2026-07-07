using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SDKCONTPAQNGLib;
using System.Windows.Forms;

namespace POLIZAS
{
    class SDK
    {
        public static TSdkSesion lSdkSesion = new TSdkSesion();
         
        public static void carga(string empresa) 
        { 
            lSdkSesion.abreEmpresa(empresa);
        }

        public static void inicia_sesion()
        {
             string lEmpresa;

            switch(SESION.iSistemas)
            {
                case 0:
                    lEmpresa = "ctVarias_Polizas";

                    if(SDK.lSdkSesion.conexionActiva == 0)
                    {
                        SDK.lSdkSesion.iniciaConexion();
                    }
                    if(SDK.lSdkSesion.conexionActiva == 1 && SDK.lSdkSesion.ingresoUsuario == 0)
                    {
                       SDK.lSdkSesion.firmaUsuario();
                    }
                    if(SDK.lSdkSesion.conexionActiva == 1 && SDK.lSdkSesion.ingresoUsuario == 1)
                    {
                        SDK.carga(lEmpresa);//abrimos empresa
                        
                        MessageBox.Show("Se abrio Correctamente La Empresa " + lEmpresa);
                    }
                    break;

                default:
                    break;



            } 
        }
    }
}
