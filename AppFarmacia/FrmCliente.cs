using System;
using System.Collections.Generic;
using System.Windows.Forms;
using FarmaciaApp.Datos;
using FarmaciaApp.Modelos;

namespace FarmaciaApp
{
    public partial class FrmCliente : Form
    {
        private readonly Usuario usuarioActual;
        private readonly MedicamentoDAL medicamentoDal = new MedicamentoDAL();
        private readonly PedidoDAL pedidoDal = new PedidoDAL();
        private readonly List<ItemCarrito> carrito = new List<ItemCarrito>();

        public FrmCliente(Usuario u)
        {
            InitializeComponent();
            usuarioActual = u;
        }

        private void FrmCliente_Load(object sender, EventArgs e)
        {
            CargarInventario();
            RefrescarCarrito();
        }

        private void CargarInventario()
        {
            dgvInventario.DataSource = medicamentoDal.Listar();
        }

        private void RefrescarCarrito()
        {
            dgvCarrito.DataSource = null;
            dgvCarrito.DataSource = carrito;
        }

        private void btnAgregarCarrito_Click(object sender, EventArgs e)
        {
            if (dgvInventario.CurrentRow == null) return;

            var m = (Medicamento)dgvInventario.CurrentRow.DataBoundItem;
            int cantidad = (int)nudCantidad.Value;

            if (cantidad <= 0)
            {
                MessageBox.Show("Cantidad debe ser mayor a 0.");
                return;
            }

            carrito.Add(new ItemCarrito
            {
                IdMedicamento = m.IdMedicamento,
                Nombre = m.Nombre,
                Cantidad = cantidad,
                PrecioUnitario = m.Precio
            });

            RefrescarCarrito();
        }

        private void btnConfirmarPedido_Click(object sender, EventArgs e)
        {
            if (carrito.Count == 0)
            {
                MessageBox.Show("El carrito está vacío.");
                return;
            }

            try
            {
                pedidoDal.CrearPedido(usuarioActual.IdUsuario, carrito);
                MessageBox.Show("Pedido realizado correctamente.");
                carrito.Clear();
                RefrescarCarrito();
                CargarInventario();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al realizar el pedido: " + ex.Message);
            }
        }
    }
}
