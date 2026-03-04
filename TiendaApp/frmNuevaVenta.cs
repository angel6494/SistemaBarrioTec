using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TiendaApp.Controllers;
using TiendaApp.Models;

namespace TiendaApp
{

    public partial class frmNuevaVenta : Form
    {

        private int selectedClienteId = 0;
        private VentaController ventaController = new VentaController();
        public frmNuevaVenta()
        {
            InitializeComponent();
        }
        private void CalcularTotal()
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dgvDetalle.Rows)
            {
                total += Convert.ToDecimal(row.Cells["Subtotal"].Value);
            }

            txtTotal.Text = total.ToString("0.00");
        }

        private void dgvDetalle_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            using (frmBusquedaCliente buscador = new frmBusquedaCliente())
            {
                if (buscador.ShowDialog() == DialogResult.OK)
                {
                    txtClienteNombre.Text = buscador.ClienteSeleccionado.Nombre;
                    selectedClienteId = buscador.ClienteSeleccionado.Id;
                }
            }
        }

        private void btnBuscarArticulo_Click(object sender, EventArgs e)
        {
            using (frmBusquedaArticulo buscador = new frmBusquedaArticulo())
            {
                if (buscador.ShowDialog() == DialogResult.OK)
                {
                    var articulo = buscador.ArticuloSeleccionado;

                    int cantidad = 1; // luego puedes mejorarlo con input

                    decimal subtotal = articulo.Precio * cantidad;

                    dgvDetalle.Rows.Add(
                        articulo.Id,
                        articulo.Nombre,
                        cantidad,
                        articulo.Precio,
                        subtotal
                    );

                    CalcularTotal();
                }
            }
        }

        private void btnGuardarVenta_Click(object sender, EventArgs e)
        {
            if (selectedClienteId == 0)
            {
                MessageBox.Show("Debe seleccionar un cliente");
                return;
            }

            if (dgvDetalle.Rows.Count == 0)
            {
                MessageBox.Show("Debe agregar al menos un artículo");
                return;
            }
            /*foreach (DataGridViewRow row in dgvDetalle.Rows)
            {
                MessageBox.Show(
                    row.Cells["ArticuloId"].Value.ToString()
                );
            }*/

            Venta venta = new Venta();
            venta.ClienteId = selectedClienteId;
            venta.Total = Convert.ToDecimal(txtTotal.Text);

            foreach (DataGridViewRow row in dgvDetalle.Rows)
            {
                DetalleVenta detalle = new DetalleVenta();
                detalle.ArticuloId = Convert.ToInt32(row.Cells["ArticuloId"].Value);
                detalle.Cantidad = Convert.ToInt32(row.Cells["Cantidad"].Value);
                detalle.Subtotal = Convert.ToDecimal(row.Cells["Subtotal"].Value);

                venta.Detalles.Add(detalle);
            }

            try
            {
                ventaController.RegistrarVenta(venta);
                MessageBox.Show("Venta registrada correctamente");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void frmNuevaVenta_Load(object sender, EventArgs e)
        {

        }

        private void dgvDetalle_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvDetalle.Rows[e.RowIndex];

            if (row.Cells["Cantidad"].Value == null) return;

            if (!int.TryParse(row.Cells["Cantidad"].Value.ToString(), out int cantidad))
            {
                MessageBox.Show("Cantidad inválida");
                row.Cells["Cantidad"].Value = 1;
                cantidad = 1;
            }

            if (cantidad <= 0)
            {
                MessageBox.Show("La cantidad debe ser mayor que 0");
                row.Cells["Cantidad"].Value = 1;
                cantidad = 1;
            }

            decimal precio = Convert.ToDecimal(row.Cells["Precio"].Value);

            decimal subtotal = precio * cantidad;

            row.Cells["Subtotal"].Value = subtotal;

            CalcularTotal();
        }
    }
}
