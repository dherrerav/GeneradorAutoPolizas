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
    public partial class POLIZAS : Form
    {
       

        int lResult;
        
        public POLIZAS()
        {
            InitializeComponent();
        }
             

        private void btnEgreso_Click(object sender, EventArgs e)
        {
            //Se llama el Método Asocia
            SDK_ASOCIA_PAGO.asocia();
        }



       

       
    }
}
