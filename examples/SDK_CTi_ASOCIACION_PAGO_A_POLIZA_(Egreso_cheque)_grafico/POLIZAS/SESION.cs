using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SDKCONTPAQNGLib;

namespace POLIZAS
{
    public partial class SESION : Form
    {
       
       
        public SESION()
        {
            InitializeComponent();
        }

        
               
        private void button1_Click(object sender, EventArgs e)
        {
            //abrimos el formulario de poliza
            var form = new POLIZAS();
            form.Show();

        }

        //Inicio de sesion en el combobox
        public static int iSistemas;
        public void cmbEmpresa_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 0 = Empresa1, 1 = empresa2 
          iSistemas = cmbEmpresa.SelectedIndex;
          SDK.inicia_sesion();

        }
        //cerrar Empresa
        private void button2_Click(object sender, EventArgs e)
        {
            SDK.lSdkSesion.cierraEmpresa();//cerramos sesion Empresa
            SDK.lSdkSesion.finalizaConexion();//Finalizamos Conexion
        }

        private void SESION_FormClosing(object sender, FormClosingEventArgs e)
        {
                       
                SDK.lSdkSesion.finalizaConexion();//Finalizamos Conexion
                MessageBox.Show("CIERRA SESION SDK");

            }

        private void SESION_Load(object sender, EventArgs e)
        {

        }


    }
}
