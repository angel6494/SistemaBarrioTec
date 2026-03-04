using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TiendaApp.Models;
using System.Data.SqlClient;
using TiendaApp.Data;

namespace TiendaApp
{
    
    
    public partial class frmBusquedaCliente : Form
    {
        public Cliente ClienteSeleccionado { get; set; }
        public frmBusquedaCliente()
        {
            InitializeComponent();
        }

        private void CargarClientes(string filtro = "")
        {
            using (SqlConnection conn = DbContext.Instance.GetConnection())
            {
                conn.Open();

                string sql = @"SELECT Id, Nombre, NIT
                       FROM Clientes
                       WHERE Nombre LIKE @filtro
                       ORDER BY Nombre";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@filtro", "%" + filtro + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvClientes.DataSource = dt;
            }
        }
        private void frmBusquedaCliente_Load(object sender, EventArgs e)
        {
            CargarClientes();
        }
        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvClientes.CurrentRow == null) return;

            ClienteSeleccionado = new Cliente
            {
                Id = Convert.ToInt32(dgvClientes.CurrentRow.Cells["Id"].Value),
                Nombre = dgvClientes.CurrentRow.Cells["Nombre"].Value.ToString(),
                NIT = dgvClientes.CurrentRow.Cells["NIT"].Value.ToString()
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void txtFiltro_TextChanged(object sender, EventArgs e)
        {
            CargarClientes(txtFiltro.Text);
        }

        private void frmBusquedaCliente_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
