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

    public partial class frmClientes : Form
    {
        private void frmClientes_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        }
        private int clienteId = 0;
        private void Limpiar()
        {
            clienteId = 0;
            txtNombre.Clear();
            txtNIT.Clear();
            txtNombre.Focus();
        }
        private void CargarClientes()
        {
            using (SqlConnection conn = DbContext.Instance.GetConnection())
            {
                conn.Open();

                string sql = "SELECT Id, Nombre, NIT FROM Clientes ORDER BY Nombre";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvClientes.DataSource = dt;
                dgvClientes.Columns["Id"].Visible = false;
            }
        }
        public frmClientes()
        {
            InitializeComponent();
        }

        private void frmClientes_Load(object sender, EventArgs e)
        {
            CargarClientes();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese el nombre");
                return;
            }

            using (SqlConnection conn = DbContext.Instance.GetConnection())
            {
                conn.Open();

                SqlCommand cmd;

                if (clienteId == 0)
                {
                    // INSERT
                    string sql = "INSERT INTO Clientes (Nombre, NIT) VALUES (@n, @nit)";
                    cmd = new SqlCommand(sql, conn);
                }
                else
                {
                    // UPDATE
                    string sql = "UPDATE Clientes SET Nombre=@n, NIT=@nit WHERE Id=@id";
                    cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", clienteId);
                }

                cmd.Parameters.AddWithValue("@n", txtNombre.Text);
                cmd.Parameters.AddWithValue("@nit", txtNIT.Text);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Cliente guardado correctamente");

            Limpiar();
            CargarClientes();
        }

        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvClientes.CurrentRow == null) return;

            clienteId = Convert.ToInt32(
                dgvClientes.CurrentRow.Cells["Id"].Value);

            txtNombre.Text =
                dgvClientes.CurrentRow.Cells["Nombre"].Value.ToString();

            txtNIT.Text =
                dgvClientes.CurrentRow.Cells["NIT"].Value.ToString();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            if (clienteId == 0)
            {
                MessageBox.Show("Seleccione un cliente");
                return;
            }

            if (MessageBox.Show("¿Eliminar cliente?",
                "Confirmar",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection conn = DbContext.Instance.GetConnection())
                {
                    conn.Open();

                    string sql = "DELETE FROM Clientes WHERE Id=@id";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", clienteId);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Cliente eliminado");
                Limpiar();
                CargarClientes();
            }
        }
    }
}
