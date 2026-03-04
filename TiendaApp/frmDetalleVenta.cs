using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using TiendaApp.Data;

namespace TiendaApp
{
    public partial class frmDetalleVenta : Form
    {
        private int ventaId;
        private void frmDetalleVenta_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        }
        private void CargarDetalle()
        {
            using (SqlConnection conn = DbContext.Instance.GetConnection())
            {
                conn.Open();

                string sql = @"SELECT A.Nombre,
                              D.Cantidad,
                              D.Subtotal
                       FROM DetalleVentas D
                       INNER JOIN Articulos A 
                           ON D.ArticuloId = A.Id
                       WHERE D.VentaId = @id";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", ventaId);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvDetalleVenta.DataSource = dt;

                dgvDetalleVenta.Columns["Nombre"].HeaderText = "Artículo";
                dgvDetalleVenta.Columns["Cantidad"].HeaderText = "Cantidad";
                dgvDetalleVenta.Columns["Subtotal"].HeaderText = "Subtotal";
            }
        }
        public frmDetalleVenta(int id)
        {
            InitializeComponent();
            ventaId = id;
        }

        private void frmDetalleVenta_Load(object sender, EventArgs e)
        {
            CargarDetalle();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
