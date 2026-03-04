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
    // Mejora final para evidencia de control de versiones
    public partial class frmHistorialVentas : Form
    {
        private void frmHistorialVentas_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        }
        private void CargarVentas()
        {
            using (SqlConnection conn = DbContext.Instance.GetConnection())
            {
                conn.Open();

                string sql = @"SELECT V.Id, 
                              V.Fecha, 
                              C.Nombre AS Cliente, 
                              V.Total
                       FROM Ventas V
                       INNER JOIN Clientes C 
                           ON V.ClienteId = C.Id
                       ORDER BY V.Fecha DESC";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvVentas.DataSource = dt;

                dgvVentas.Columns["Id"].HeaderText = "ID Venta";
                dgvVentas.Columns["Fecha"].HeaderText = "Fecha";
                dgvVentas.Columns["Cliente"].HeaderText = "Cliente";
                dgvVentas.Columns["Total"].HeaderText = "Total";
            }
        }
        private void EliminarVenta(int id)
        {
            using (SqlConnection conn = DbContext.Instance.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    // 1️⃣ Eliminar detalles
                    string sqlDetalle = "DELETE FROM DetalleVentas WHERE VentaId=@id";
                    SqlCommand cmdDetalle = new SqlCommand(sqlDetalle, conn, tran);
                    cmdDetalle.Parameters.AddWithValue("@id", id);
                    cmdDetalle.ExecuteNonQuery();

                    // 2️⃣ Eliminar venta
                    string sqlVenta = "DELETE FROM Ventas WHERE Id=@id";
                    SqlCommand cmdVenta = new SqlCommand(sqlVenta, conn, tran);
                    cmdVenta.Parameters.AddWithValue("@id", id);
                    cmdVenta.ExecuteNonQuery();

                    tran.Commit();
                    MessageBox.Show("Venta eliminada correctamente");
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Error al eliminar: " + ex.Message);
                }
            }
        }
        public frmHistorialVentas()
        {
            InitializeComponent();
        }

        private void frmHistorialVentas_Load(object sender, EventArgs e)
        {
            CargarVentas();
        }

        private void dgvVentas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvVentas.CurrentRow == null) return;

            int ventaId = Convert.ToInt32(
                dgvVentas.CurrentRow.Cells["Id"].Value);

            frmDetalleVenta detalle = new frmDetalleVenta(ventaId);
            detalle.ShowDialog();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvVentas.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una venta");
                return;
            }

            int ventaId = Convert.ToInt32(
                dgvVentas.CurrentRow.Cells["Id"].Value);

            if (MessageBox.Show("¿Eliminar esta venta?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) == DialogResult.No)
                return;

            EliminarVenta(ventaId);
            CargarVentas();
        }
    }
}
