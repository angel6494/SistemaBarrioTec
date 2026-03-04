using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

 // Commit construccion de formulario principal

namespace TiendaApp
{
    public partial class frmMenuPrincipal : Form
    {
        private void frmMenuPrincipal_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                Application.Exit();
        }
        public frmMenuPrincipal()
        {
            InitializeComponent();
        }

        private void frmMenuPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void btnVenta_Click(object sender, EventArgs e)
        {
            frmNuevaVenta venta = new frmNuevaVenta();
            venta.Show();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            frmClientes clientes = new frmClientes();
            clientes.Show();
        }

        private void btnArticulos_Click(object sender, EventArgs e)
        {
            frmArticulos articulos = new frmArticulos();
            articulos.Show();
        }

        private void btnHistorial_Click(object sender, EventArgs e)
        {
            frmHistorialVentas historial = new frmHistorialVentas();
            historial.Show();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
