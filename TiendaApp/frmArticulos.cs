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
    public partial class frmArticulos : Form
    {
        private int articuloId = 0;
        private void frmArticulos_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        }
        private void Limpiar()
        {
            articuloId = 0;
            txtNombre.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
            txtNombre.Focus();
        }
        private void CargarArticulos()
        {
            using (SqlConnection conn = DbContext.Instance.GetConnection())
            {
                conn.Open();

                string sql = "SELECT Id, Nombre, Precio, Stock FROM Articulos ORDER BY Nombre";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvArticulos.DataSource = dt;
                dgvArticulos.Columns["Id"].Visible = false;
            }
        }
        public frmArticulos()
        {
            InitializeComponent();
        }

        private void frmArticulos_Load(object sender, EventArgs e)
        {
            CargarArticulos();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese el nombre");
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio))
            {
                MessageBox.Show("Precio inválido");
                return;
            }

            if (!int.TryParse(txtStock.Text, out int stock))
            {
                MessageBox.Show("Stock inválido");
                return;
            }

            if (stock < 0)
            {
                MessageBox.Show("El stock no puede ser negativo");
                return;
            }

            using (SqlConnection conn = DbContext.Instance.GetConnection())
            {
                conn.Open();

                SqlCommand cmd;

                if (articuloId == 0)
                {
                    // INSERT
                    string sql = "INSERT INTO Articulos (Nombre, Precio, Stock) VALUES (@n, @p, @s)";
                    cmd = new SqlCommand(sql, conn);
                }
                else
                {
                    // UPDATE
                    string sql = "UPDATE Articulos SET Nombre=@n, Precio=@p, Stock=@s WHERE Id=@id";
                    cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", articuloId);
                }

                cmd.Parameters.AddWithValue("@n", txtNombre.Text);
                cmd.Parameters.AddWithValue("@p", precio);
                cmd.Parameters.AddWithValue("@s", stock);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Artículo guardado correctamente");

            Limpiar();
            CargarArticulos();
        }

        private void dgvArticulos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvArticulos.CurrentRow == null) return;

            articuloId = Convert.ToInt32(
                dgvArticulos.CurrentRow.Cells["Id"].Value);

            txtNombre.Text =
                dgvArticulos.CurrentRow.Cells["Nombre"].Value.ToString();

            txtPrecio.Text =
                dgvArticulos.CurrentRow.Cells["Precio"].Value.ToString();

            txtStock.Text =
                dgvArticulos.CurrentRow.Cells["Stock"].Value.ToString();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (articuloId == 0)
            {
                MessageBox.Show("Seleccione un artículo");
                return;
            }

            if (MessageBox.Show("¿Eliminar artículo?",
                "Confirmar",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection conn = DbContext.Instance.GetConnection())
                {
                    conn.Open();

                    string sql = "DELETE FROM Articulos WHERE Id=@id";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", articuloId);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Artículo eliminado");
                Limpiar();
                CargarArticulos();
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
