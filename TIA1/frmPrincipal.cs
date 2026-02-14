using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TIA1
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void tablasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTablas tablas = new frmTablas();
            tablas.Show();
            this.Hide();
            
        }

        private void facturacionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmFacturacion facturacion = new frmFacturacion();
            facturacion.Show();
            this.Hide();
        }

        private void seguridadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSeguridad seguridad = new frmSeguridad();
            seguridad.Show();
            this.Hide();
        }

        private void ayudaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAyuda ayuda = new frmAyuda();
            ayuda.Show();
            this.Hide();
        }
    }
}
