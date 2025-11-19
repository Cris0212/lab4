using System;
using System.Collections.Generic;
using System.Windows.Forms;
using FarmaciaApp.Datos;
using FarmaciaApp.Modelos;

namespace FarmaciaApp
{
    public partial class FrmAdmin : Form
    {
        private readonly Usuario usuarioActual;
        private readonly MedicamentoDAL medicamentoDal = new MedicamentoDAL();

        public FrmAdmin(Usuario u)
        {
            InitializeComponent();
            usuarioActual = u;
        }

        private void FrmAdmin_Load(object sender, EventArgs e)
        {
            CargarMedicamentos();
        }

        private void CargarMedicamentos()
        {
            List<Medicamento> lista = medicamentoDal.Listar();
            dgvMedicamentos.DataSource = lista;
        }

        private Medicamento LeerFormulario()
        {
            int.TryParse(txtId.Text, out int id);
            int.TryParse(txtCantidad.Text, out int cantidad);
            decimal.TryParse(txtPrecio.Text, out decimal precio);

            return new Medicamento
            {
                IdMedicamento = id,
                Nombre = txtNombre.Text.Trim(),
                Imagen = txtImagen.Text.Trim(),
                Cantidad = cantidad,
                Precio = precio
            };
        }

        private void dgvMedicamentos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMedicamentos.CurrentRow == null) return;

            var m = (Medicamento)dgvMedicamentos.CurrentRow.DataBoundItem;
            txtId.Text = m.IdMedicamento.ToString();
            txtNombre.Text = m.Nombre;
            txtImagen.Text = m.Imagen;
            txtCantidad.Text = m.Cantidad.ToString();
            txtPrecio.Text = m.Precio.ToString("0.00");
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var m = LeerFormulario();
            m.IdMedicamento = 0; // para asegurarnos
            medicamentoDal.Agregar(m);
            CargarMedicamentos();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            var m = LeerFormulario();
            if (m.IdMedicamento <= 0)
            {
                MessageBox.Show("Seleccione un medicamento.");
                return;
            }
            medicamentoDal.Modificar(m);
            CargarMedicamentos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id) || id <= 0)
            {
                MessageBox.Show("Seleccione un medicamento.");
                return;
            }

            medicamentoDal.Eliminar(id);
            CargarMedicamentos();
        }

        private void btnReabastecer_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id) || id <= 0)
            {
                MessageBox.Show("Seleccione un medicamento.");
                return;
            }

            if (!int.TryParse(txtCantidad.Text, out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Cantidad inválida.");
                return;
            }

            medicamentoDal.Reabastecer(id, cantidad);
            CargarMedicamentos();
        }
    }
}
