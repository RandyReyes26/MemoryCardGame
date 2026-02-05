using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JuegoCartasMemoria
{
    public partial class frmMenuPrincipal : Form
    {
        public frmMenuPrincipal()
        {
            InitializeComponent();
        }

        private void btnSalir_Click_1(object sender, EventArgs e)
        {
            Application.Exit();

        }

        private void btnReglas_Click(object sender, EventArgs e)
        {
            frmReglas reglas = new frmReglas();
            reglas.ShowDialog(); // Modal

        }

        private void btnJugar_Click(object sender, EventArgs e)
        {
            frmJuego juego = new frmJuego();
            juego.Show();
            this.Hide(); // Oculta el menú
        }

        private void frmMenuPrincipal_Load(object sender, EventArgs e)
        {

        }
    }
}
