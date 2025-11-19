using FarmaciaApp.Datos;
using FarmaciaApp.Modelos;
using System;
using System.Windows.Forms;

namespace FarmaciaApp
{
    public partial class FrmLogin : Form
    {
        private readonly UsuarioDAL usuarioDal = new UsuarioDAL();

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUsuario.Text.Trim();
            string pass = txtContraseña.Text.Trim();

            Usuario u = usuarioDal.Login(user, pass);

            if (u == null)
            {
                MessageBox.Show("Usuario o contraseña incorrectos");
                return;
            }

            this.Hide();
            if (u.Rol.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                var frm = new FrmAdmin(u);
                frm.FormClosed += (s, args) => this.Show();
                frm.Show();
            }
            else
            {
                var frm = new FrmCliente(u);
                frm.FormClosed += (s, args) => this.Show();
                frm.Show();
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            string user = txtUsuario.Text.Trim();
            string pass = txtContraseña.Text.Trim();

            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Debe escribir usuario y contraseña.");
                return;
            }

            int id = usuarioDal.RegistrarCliente(user, pass);

            if (id > 0)
                MessageBox.Show("Cliente registrado correctamente.");
            else
                MessageBox.Show("No se pudo registrar el cliente.");
        }
    }
}
