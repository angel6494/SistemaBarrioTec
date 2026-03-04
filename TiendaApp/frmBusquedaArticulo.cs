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
using TiendaApp.Data;
using System.Data.SqlClient;



namespace TiendaApp
{

    public partial class frmBusquedaArticulo : Form
    {
        private void CargarArticulos(string filtro = "")
        {
            using (SqlConnection conn = DbContext.Instance.GetConnection())
            {
                conn.Open();

                string sql = @"SELECT Id, Nombre, Precio, Stock
                       FROM Articulos
                       WHERE Nombre LIKE @filtro
                       ORDER BY Nombre";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@filtro", "%" + filtro + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvArticulos.DataSource = dt;

                dgvArticulos.Columns["Id"].Visible = false;
            }
        }
        public Articulo ArticuloSeleccionado { get; set; }
        public frmBusquedaArticulo()
        {
            InitializeComponent();
        }

        private void frmBusquedaArticulo_Load(object sender, EventArgs e)
        {
            CargarArticulos();
            txtFiltro.Focus();
        }

        private void txtFiltro_TextChanged(object sender, EventArgs e)
        {
            CargarArticulos(txtFiltro.Text);
        }

        private void frmBusquedaArticulo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }
        private void dgvArticulos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvArticulos.CurrentRow == null) return;

            int stock = Convert.ToInt32(dgvArticulos.CurrentRow.Cells["Stock"].Value);

            if (stock <= 0)
            {
                MessageBox.Show("Este artículo no tiene stock disponible.");
                return;
            }

            ArticuloSeleccionado = new Articulo
            {
                Id = Convert.ToInt32(dgvArticulos.CurrentRow.Cells["Id"].Value),
                Nombre = dgvArticulos.CurrentRow.Cells["Nombre"].Value.ToString(),
                Precio = Convert.ToDecimal(dgvArticulos.CurrentRow.Cells["Precio"].Value),
                Stock = stock
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
